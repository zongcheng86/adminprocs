<template>
	<div class="reportCustomQuery-container">
		<el-card shadow="hover" style="margin-bottom: 10px">
			<!-- <template #header>
				<el-icon size="16" style="margin-right: 3px; display: inline; vertical-align: middle"> <ele-Setting /> </el-icon>
				<span> 条件配置 </span>
			</template> -->

			<el-divider>数据显示列配置</el-divider>
			<el-row :gutter="10">
				<el-col :xs="24" :sm="12" :md="12" :lg="12" :xl="12" class="mb20">
					<el-form-item label="表名">
						<el-select v-model="state.selectedTables" multiple filterable @change="onTableChange">
							<el-option v-for="item in state.dbTables" :key="item.name" :label="`${item.description ? item.description : ''}[${item.name}]`" :value="item.name" />
						</el-select>
					</el-form-item>
				</el-col>
				<el-col :xs="24" :sm="12" :md="12" :lg="12" :xl="12">
					<el-form-item label="列名">
						<el-select v-model="state.selectedColumns" multiple filterable @change="onColumnsChange">
							<el-option
								v-for="column in state.dbColumns"
								:key="column.dbColumnName"
								:label="`${column.tableDescription ? column.tableDescription : ''}.${column.columnDescription ? column.columnDescription : ''}[${column.tableName}.${column.dbColumnName}]`"
								:value="`${column.tableName}.${column.dbColumnName}`"
							/>
						</el-select>
					</el-form-item>
				</el-col>
			</el-row>

			<el-row :gutter="10" style="text-align: center">
				<el-col :xs="24" :sm="12" :md="12" :lg="12" :xl="12" class="mb20">
					<!-- 查询条件配置 -->
					<el-divider>
						查询条件配置
						<el-button type="primary" icon="ele-Plus" plain circle @click="addCondition"></el-button>
						<el-button type="danger" icon="ele-Delete" plain circle @click="clearCondition"></el-button>
					</el-divider>
					<div class="conditions-container">
						<div v-for="(condition, index) in state.queryConditions" :key="index" class="condition-item">
							<!-- 表选择项 -->
							<el-select v-model="condition.table" @change="changeConditionTable(condition)" style="width: 400px">
								<el-option v-for="item in state.dbTables" :key="item.name" :label="`${item.description ? item.description : ''}[${item.name}]`" :value="item.name" />
							</el-select>
							<!-- 列选择项 -->
							<el-select v-model="condition.column" style="width: 400px" @change="changeConditionColumn(condition)">
								<el-option
									v-for="column in condition.columns"
									:key="column.dbColumnName"
									:label="`${column.columnDescription ? column.columnDescription : ''}[${column.dbColumnName}]`"
									:value="`${column.tableName}.${column.dbColumnName}`"
								/>
							</el-select>
							<!-- 操作符选择项 -->
							<el-select v-model="condition.operator" style="width: 250px">
								<el-option label="等于" value="=" />
								<el-option label="不等于" value="!=" />
								<el-option label="大于" value=">" />
								<el-option label="小于" value="<" />
								<el-option label="大于等于" value=">=" />
								<el-option label="小于等于" value="<=" />
								<el-option label="包含" value="LIKE" />
							</el-select>
							<!-- 值填写项 -->
							<el-input-number v-if="condition.dataType == 'bigint' || condition.dataType == 'int8'" v-model="condition.value" controls-position="right" class="w100" />
							<el-date-picker v-else-if="condition.dataType == 'datetime' || condition.dataType == 'timestamp'" v-model="condition.value" type="datetime" class="w100" />
							<el-input v-else v-model="condition.value" />
							<!-- 删除按钮 -->
							<el-button type="danger" icon="ele-CloseBold" plain circle @click="removeCondition(index)"></el-button>
						</div>
					</div>
				</el-col>

				<el-col :xs="24" :sm="12" :md="12" :lg="12" :xl="12" class="mb20">
					<!-- 数据排序配置 -->
					<el-divider>
						数据排序配置
						<el-button type="primary" icon="ele-Plus" plain circle @click="addSortCondition"></el-button>
						<el-button type="danger" icon="ele-Delete" plain circle @click="clearSortCondition"></el-button>
					</el-divider>
					<div class="conditions-container">
						<div v-for="(sortCondition, index) in state.sortConditions" :key="index" class="condition-item">
							<!-- 表选择项 -->
							<el-select v-model="sortCondition.table" @change="changeConditionTable(sortCondition)">
								<el-option v-for="item in state.dbTables" :key="item.name" :label="`${item.description ? item.description : ''}[${item.name}]`" :value="item.name" />
							</el-select>
							<!-- 列选择项 -->
							<el-select v-model="sortCondition.column">
								<el-option
									v-for="column in sortCondition.columns"
									:key="column.dbColumnName"
									:label="`${column.columnDescription ? column.columnDescription : ''}[${column.dbColumnName}]`"
									:value="`${column.tableName}.${column.dbColumnName}`"
								/>
							</el-select>
							<!-- 排序序号 -->
							<el-input-number v-model="sortCondition.sortOrder" style="width: 180px" controls-position="right" />
							<!-- 删除按钮 -->
							<el-button type="danger" icon="ele-CloseBold" plain circle @click="removeSortCondition(index)"></el-button>
						</div>
					</div>
				</el-col>
			</el-row>

			<!-- 操作按钮 -->
			<el-row :gutter="10" style="text-align: center">
				<el-col :xs="24" :sm="24" :md="24" :lg="24" :xl="24" class="mb20">
					<el-button icon="ele-View" type="primary" plain @click="generateSQL">预览SQL</el-button>
					<el-button icon="ele-Position" type="primary" @click="executeSQL">执行查询</el-button>
					<el-button icon="ele-FolderOpened" @click="openSchema">打开方案</el-button>
					<el-button icon="ele-DocumentCopy" @click="saveSchema">保存方案</el-button>
				</el-col>
			</el-row>

			<!-- SQL语句预览 -->
			<el-row :gutter="10">
				<el-col :xs="24" :sm="24" :md="24" :lg="24" :xl="24" class="">
					<el-input v-model="state.sqlString" type="textarea" :rows="5" disabled style="color: red" />
				</el-col>
			</el-row>
		</el-card>

		<!-- 查询结果展示 - 直接显示表格 -->
		<el-card shadow="hover">
			<template #header>
				<el-icon size="16" style="margin-right: 3px; display: inline; vertical-align: middle"> <ele-Tickets /> </el-icon>
				<span> 查询结果 </span>
			</template>
			<el-table :data="formattedTableData" style="width: 100%" height="calc(100% - 30px)" v-if="state.selectedColumnDetails.length > 0">
				<el-table-column v-for="(column, index) in state.selectedColumnDetails" :key="index" :label="`${column.tableDescription}.${column.columnDescription}`" :prop="`col${index}`"> </el-table-column>
			</el-table>
		</el-card>
	</div>
</template>

<!-- 报表自定义查询 -->
<script lang="ts" setup name="sysReportCustomQuery">
import { reactive, onMounted, computed } from 'vue';
import { ElMessage } from 'element-plus';
// import { format } from 'sql-formatter';

import { getAPI } from '/@/utils/axios-utils';
import { SysDatabaseApi } from '/@/api-services/system/api';
import { DbTableInfo } from '/@/api-services/system/models';

// 定义状态
const state = reactive({
	// 数据库表和列集合
	dbTables: [] as Array<DbTableInfo>,
	dbColumns: [] as any,
	selectedTables: [] as any,
	selectedColumns: [] as any,
	selectedColumnDetails: [] as any,
	// 查询条件配置
	queryConditions: [] as Array<{
		table: string;
		column: string;
		operator: string; // 操作符
		value: string; // 值
		columns: any;
		dataType: string; // 列数据类型
	}>,
	// 数据排序配置
	sortConditions: [] as Array<{
		table: string;
		column: string;
		sortOrder: number;
		columns: any;
	}>,
	// SQL语句
	sqlString: 'select * from xxx',
	// 查询结果
	queryResults: [] as Array<{
		columns: string[];
		data: any[][];
	}>,
});

// 页面初始化
onMounted(async () => {
	// 查询表列表
	const res: any = await getAPI(SysDatabaseApi).apiSysDatabaseTableListConfigIdGet('1300000000001');
	res.data.result.forEach((element: any) => {
		// 排除zero_开头的表
		if (!element.name.startsWith('zero_')) {
			state.dbTables.push(element);
		}
	});
});

// 当选择表时，加载对应的列
const onTableChange = async () => {
	state.dbColumns = [];
	if (!state.selectedTables) return;

	state.selectedTables.forEach(async (element: string) => {
		// 获取当前选择表的详细项
		const tableInfo = state.dbTables.find((table) => table.name === element);
		const res: any = await getAPI(SysDatabaseApi).apiSysDatabaseColumnListTableNameConfigIdGet(element, '1300000000001');
		if (res.data.result && Array.isArray(res.data.result)) {
			res.data.result.forEach((newColumn: any) => {
				const columnWithTableDesc = {
					...newColumn,
					tableDescription: tableInfo ? tableInfo.description : '', // 添加表描述
				};
				state.dbColumns.push(columnWithTableDesc);
			});
		}
	});
};

// 查询条件表改变时
const changeConditionTable = async (condition: any) => {
	const res: any = await getAPI(SysDatabaseApi).apiSysDatabaseColumnListTableNameConfigIdGet(condition.table, '1300000000001');
	condition.columns = res.data.result;
	condition.column = undefined;
	condition.value = undefined;
};

// 查询条件列改变时
const changeConditionColumn = async (condition: any) => {
	// 获取当前列数据类型
	var column = condition.columns.find((column: any) => column.tableName + '.' + column.dbColumnName == condition.column);
	if (column) {
		condition.dataType = column.dataType;
		condition.value = undefined;
	}
};

// 当列选择变化时触发，实现勾选与列表的关联
const onColumnsChange = () => {
	// 清除之前的查询结果，确保下一次查询基于最新选择的列
	state.sqlString = '';
	state.selectedColumnDetails = [];

	// 更新已选择列的完整信息
	if (state.selectedColumns.length <= 0 || state.dbColumns.length <= 0) return;
	state.selectedColumns.forEach((colFullName: string) => {
		// 解析列名，格式为"表名.列名"
		const [tableName, dbColumnName] = colFullName.split('.');
		// 如果解析成功，在columns中查找匹配的项
		if (tableName && dbColumnName) {
			const matchedColumn = state.dbColumns.find((column: any) => column.tableName === tableName && column.dbColumnName === dbColumnName);
			// 如果找到匹配项，添加到selectedColumnDetails
			if (matchedColumn) {
				state.selectedColumnDetails.push(matchedColumn);
				return;
			}
		}
	});
};

// 添加查询条件
const addCondition = () => {
	state.queryConditions.push({
		table: '',
		column: '',
		operator: '=',
		value: '',
		columns: [],
		dataType: '',
	});
};

// 移除查询条件
const removeCondition = (index: number) => {
	state.queryConditions.splice(index, 1);
};

// 清除所有查询条件
const clearCondition = () => {
	state.queryConditions = [];
};

// 添加排序条件
const addSortCondition = () => {
	state.sortConditions.push({
		table: '',
		column: '',
		sortOrder: 10,
		columns: [],
	});
};

// 移除排序条件
const removeSortCondition = (index: number) => {
	state.sortConditions.splice(index, 1);
};

// 清除所有排序条件
const clearSortCondition = () => {
	state.sortConditions = [];
};

// 预览SQL
const generateSQL = async () => {
	var queryJson = {
		columns: state.selectedColumnDetails
			.filter((col: any) => state.selectedTables.includes(col.tableName)) // 只包含选中表的列
			.map((col: any) => ({
				table: col.tableName,
				column: col.dbColumnName,
			})),
		conditions: state.queryConditions.map((cond) => {
			return {
				table: cond.table,
				column: cond.column.includes('.') ? cond.column.split('.')[1] : cond.column,
				operator: cond.operator,
				value: cond.value,
			};
		}),
		orders: state.sortConditions.map((sortCond) => {
			return {
				table: sortCond.table,
				column: sortCond.column.includes('.') ? sortCond.column.split('.')[1] : sortCond.column,
				sort: sortCond.sortOrder,
			};
		}),
	};
	var res = await getAPI(SysDatabaseApi).apiSysDatabaseGenerateSQLPost(queryJson);
	state.sqlString = res.data.result ?? '';
	return queryJson;

	// // 格式化SQL语句
	// state.sqlString = format(state.sqlString, {
	// 	tabWidth: 4,
	// 	useTabs: false,
	// 	keywordCase: 'upper',
	// 	dataTypeCase: 'upper',
	// 	functionCase: 'upper',
	// 	logicalOperatorNewline: 'before',
	// 	language: 'transactsql',
	// });
};

// 执行SQL
const executeSQL = async () => {
	var queryJson = await generateSQL();
	var res = await getAPI(SysDatabaseApi).apiSysDatabaseExecuteSQLPost(queryJson);
	console.log(res.data.result);
	state.queryResults[0].data = res.data.result ?? [];
};

// 将二维数组数据格式化为对象数组，以便 Element Plus 的表格组件使用
const formattedTableData = computed(() => {
	if (!state.queryResults || !state.queryResults[0] || !state.queryResults[0].data) {
		return [];
	}

	// 返回所有数据
	return state.queryResults[0].data.map((row, rowIndex) => {
		const formattedRow: Record<string, any> = {};
		row.forEach((cell, cellIndex) => {
			formattedRow[`col${cellIndex}`] = cell;
		});
		return formattedRow;
	});
});

// 打开方案
const openSchema = () => {
	// 创建文件选择器
	const input = document.createElement('input');
	input.type = 'file';
	input.accept = '.json';

	input.onchange = (event) => {
		const file = (event.target as HTMLInputElement).files?.[0];
		if (!file) return;

		const reader = new FileReader();
		reader.onload = async (e) => {
			try {
				// 解析JSON文件内容
				const schemaData = JSON.parse(e.target?.result as string);
				if (schemaData.selectedTable) {
					state.selectedTables = schemaData.selectedTable;
				}
				if (schemaData.selectedColumns) {
					state.selectedColumns = schemaData.selectedColumns;
				}
				if (schemaData.queryConditions) {
					state.queryConditions = schemaData.queryConditions;
				}
				if (schemaData.sortConditions) {
					state.sortConditions = schemaData.sortConditions;
				}
				ElMessage.success('自定义查询方案加载成功');
			} catch (error) {
				ElMessage.error('自定义查询方案文件格式错误');
			}
		};

		reader.readAsText(file);
	};

	// 触发文件选择对话框
	input.click();
};

// 保存方案
const saveSchema = () => {
	if (state.queryConditions.length === 0) {
		ElMessage.warning('请先进行配置');
		return;
	}
	// 创建要保存的查询配置对象
	const schemaData = {
		selectedTable: state.selectedTables,
		selectedColumns: state.selectedColumns,
		queryConditions: state.queryConditions,
		sortConditions: state.sortConditions,
	};

	// 转换为JSON字符串
	const jsonString = JSON.stringify(schemaData, null, 2);

	// 创建Blob对象
	const blob = new Blob([jsonString], { type: 'application/json' });

	// 创建下载链接
	const url = URL.createObjectURL(blob);
	const a = document.createElement('a');
	a.href = url;
	// 设置文件名，使用表名和当前时间作为标识
	const timestamp = new Date().toLocaleString('zh-CN').replace(/[\/\s:]/g, '-');
	a.download = `自定义查询方案_${timestamp}.json`;

	// 触发下载
	document.body.appendChild(a);
	a.click();

	// 清理
	document.body.removeChild(a);
	URL.revokeObjectURL(url);
};
</script>

<style lang="scss" scoped>
.conditions-container {
	padding: 0 10px 10px 10px;
}

.condition-item {
	display: flex;
	align-items: center;
	gap: 10px;
	margin-bottom: 10px;
}
</style>
