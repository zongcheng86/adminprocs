<template>
		<el-card shadow="hover" :body-style="{ padding: '20px 20px 16px 10px', display: 'flex', width: '100%', height: '100%', alignItems: 'start' }">
			<el-form :model="state.queryParams" ref="queryForm" :show-message="false" :inlineMessage="true" label-width="auto" style="flex: 1 1 0%" @submit.prevent="handleQuery" >
				<el-row :gutter="10">
					<el-col class="mb5" :xs="24" :sm="10" :md="10" :lg="10" :xl="10">
						<el-form-item label="库名" prop="configId">
							<el-select v-model="state.configId" placeholder="库名" filterable @change="handleQueryTable">
								<el-option v-for="item in state.dbData" :key="item.configId" :label="`${item.dbName}(${item.configId})`" :value="item.configId" />
							</el-select>
						</el-form-item>
					</el-col>
				</el-row>
			</el-form>

			<el-divider style="height: calc(100% - 5px); margin: 0 10px" direction="vertical" />

			<el-row>
				<el-col>
					<el-button-group>
						<el-button type="primary" icon="ele-Search" @click="handleInitTable" :loading="options.loading">
							生成表<span v-if="state.selectedRows.length > 0">({{ state.selectedRows.length }})</span>
						</el-button>
					</el-button-group>
				</el-col>
			</el-row>
		</el-card>

		<el-card class="full-table" shadow="hover" style="margin-top: 5px">
			<vxe-grid ref="xGrid" class="xGrid-style" v-bind="options" v-on="gridEvents">
				<template #row_record="{ row }">
					<ModifyRecord :data="row" />
				</template>
			</vxe-grid>
			<div style="text-align: right; margin: 7px 8px 7px 0px; color: #666; font-size: 12px;">
				共 {{ xGrid?.getTableData ? xGrid.getTableData().fullData.length : 0 }} 条记录
			</div>
		</el-card>
</template>

<script lang="ts" setup name="entityList">
import { onMounted, reactive, ref } from 'vue';
import { ElMessageBox, ElMessage } from "element-plus";
import { useUserInfo } from '/@/stores/userInfo';

import { VxeGridInstance, VxeGridListeners, VxeGridPropTypes } from 'vxe-table';
import { useVxeTable } from '/@/hooks/useVxeTableOptionsHook';
import { Local } from '/@/utils/storage';

import { formatDate } from '/@/utils/formatTime';

import { getAPI } from '/@/utils/axios-utils';
import { SysDatabaseApi } from '/@/api-services/api';
import { getEntityClassList, initTable } from '/@/api/system/dataInit';

// 子窗口对象
const xGrid = ref<VxeGridInstance>();
const userStore = useUserInfo();

const dc = userStore.getDictItemByValue;
const dv = userStore.getDictItemByLabel;
const dl = userStore.getDictDataByCode;

// 变量
const state = reactive({
	loading: false,
	dbData: [] as any,
	configId: '',
	showAdvanceQueryUI: false,
	queryParams: {
		searchKey: undefined,
		GroupBy: [] as any,
		projectName: undefined,
		financingProjectName: undefined,
		projectType: undefined,
		constructionStatus: undefined,
		approvalNumber: undefined,
		approvalDate: undefined,
		approvalDateRange: undefined,
		constructionAddress: undefined,
	},
	localPageParam: {
		pageSize: 50 as number,
		defaultSort: { field: 'Id', order: 'asc', descStr: 'desc' },
	},
	totalSum:[] as any,
	visible: false,
	title: '',
	selectedRows: [] as any[],
});

// 本地存储参数
const localPageParamKey = 'localPageParam:entityList';

// 改变高级查询的控件显示状态
const changeAdvanceQueryUI = () => {
	state.showAdvanceQueryUI = !state.showAdvanceQueryUI;
};

// 校验表格字段权限
const checkTableColumnVisible = (tableColumnName: any) => {
	return !userStore.userTableList.includes(tableColumnName);
};

// 表格参数配置
const options = useVxeTable(
	{
		id: 'entityList',
		name: '项目信息',
		columns: [
			{ type: 'checkbox', width: 40, fixed: 'left' },
			{ type: 'seq', title: '序号', width: 50, fixed: 'left' },
			{ field: 'assemblyName', title: '程序集', minWidth: 120, showOverflow: 'tooltip', sortable: false},
			{ field: 'name', title: '名称', minWidth: 200, showOverflow: 'tooltip', sortable: false},
			{ field: 'description', title: '描述', minWidth: 200, showOverflow: 'tooltip', sortable: false},	
			// { title: '操作', fixed: 'right', width: 120, showOverflow: true, slots: { default: 'row_buttons' } },
		],
		footerMethod: ({ columns, data }) => {
			const totalSum=state.totalSum[0];
			return [
				// columns.map((column, colIndex) => {
				// 	if (colIndex === 0) {
				// 		return `合计：`
				// 	}
				// 	if (column.field === 'estimatedTotalInvestment') {
				// 		// 计算表格内总和
				// 		return `${data.reduce((sum, row) => sum + (row.estimatedTotalInvestment || 0), 0)}/总计：${totalSum?.estimatedTotalInvestment||0}`
				// 	}
				// })
			]
		},
	},
	// vxeGrid配置参数(此处可覆写任何参数)，参考vxe-table官方文档
	{
		// 代理配置//加载时不立刻获取
		proxyConfig: { autoLoad: false, ajax: { query: ({ page, sort }) => handleQueryApi(page, sort) } },
		// 排序配置
		sortConfig: { defaultSort: Local.get(localPageParamKey)?.defaultSort || state.localPageParam.defaultSort },
		// 关闭分页
		pagerConfig: { enabled: false },
		// 工具栏配置
		toolbarConfig: { export: false },
		// 行设置
		// rowConfig: { height: 80 },
		// 设置列显隐
		customConfig: {
			visibleMethod({ column }) {
			  return checkTableColumnVisible(`entityList:${column.field}`);
			},
		},
		showFooter: true, // ✅ 正确控制表尾显示
	}
);

// 页面初始化
onMounted(async () => {
	options.loading = true;
	let res = await getAPI(SysDatabaseApi).apiSysDatabaseListGet();
	state.dbData = res.data.result;

	// let appNamesRes = await getAPI(SysCodeGenApi).apiSysCodeGenApplicationNamespacesGet();
	// state.appNamespaces = appNamesRes.data.result as Array<string>;
	options.loading = false;
});

// 查询api
const handleQueryApi = async (page: VxeGridPropTypes.ProxyAjaxQueryPageParams, sort: VxeGridPropTypes.ProxyAjaxQuerySortCheckedParams) => {	
	if (state.configId) {
		return getEntityClassList(state.configId);
	}
};

// 查询操作
const handleQuery = async (reset = false) => {
	options.loading = true;
	reset ? await xGrid.value?.commitProxy('reload') : await xGrid.value?.commitProxy('query');
	options.loading = false;
};
const  listhandleQuery= async (qparams: any) => {
	await handleQuery(true);
};
// 重置操作
const resetQuery = async () => {
	state.queryParams.searchKey = undefined;
	state.queryParams.projectName = undefined;
	state.queryParams.financingProjectName = undefined;
	state.queryParams.projectType = undefined;
	state.queryParams.constructionStatus = undefined;
	state.queryParams.approvalNumber = undefined;
	state.queryParams.approvalDate = undefined;
	state.queryParams.constructionAddress = undefined;
	await xGrid.value?.commitProxy('reload');
};


// 表格事件
const gridEvents: VxeGridListeners = {
    //行单击事件
    async cellClick({ row, column }) {
		listClick(row,column);
	},
	// 多选变更事件
	checkboxChange({ records }) {
		state.selectedRows = records;
	},
	// 全选/全不选事件，确保取消全选时 selectedRows 及时清空
	checkboxAll({ records }) {
		state.selectedRows = records;
	},
	// 只对 pager-config 配置时有效，分页发生改变时会触发该事件
	async pageChange({ pageSize }) {
		state.localPageParam.pageSize = pageSize;
		Local.set(localPageParamKey, state.localPageParam);
	},
	// 当排序条件发生变化时会触发该事件
	async sortChange({ field, order }) {
		state.localPageParam.defaultSort = { field: field, order: order!, descStr: 'desc' };
		Local.set(localPageParamKey, state.localPageParam);
	},
};

// 表查询操作
const handleQueryTable = async () => {  
	if (!state.configId) {
		xGrid.value?.loadData([]);
		return;
	}
	options.loading = true;
	try {
		const res = await getEntityClassList(state.configId);
		const tableData = res?.data?.result ?? [];
		xGrid.value?.loadData(tableData);
	} catch (error) {
		ElMessage.error('加载实体类列表失败');
		xGrid.value?.loadData([]);
	} finally {
		options.loading = false;
	}
};

// 与父组件的交互逻辑
const emits = defineEmits(['list-click']);
const listClick = (row: any,column:any) => {
	emits('list-click', row,column);
};

// 生成表操作
const handleInitTable = async () => {
	if (!state.configId) {
		ElMessage.warning('请先选择库名');
		return;
	}
	if (!state.selectedRows.length) {
		ElMessage.warning('请至少选择一个实体');
		return;
	}
	options.loading = true;
	try {
		const params = {
			configId: state.configId,
			entityNames: state.selectedRows.map(row => row.name)
		};
		await initTable(params);
		ElMessage.success('生成表操作成功');
	} catch (error) {
		ElMessage.error('生成表操作失败');
	} finally {
		options.loading = false;
	}
};

// 将属性或者函数暴露给父组件
defineExpose({ listhandleQuery });
</script>

<style lang="scss" scoped>
:deep(.el-input),
:deep(.el-select),
:deep(.el-input-number) {
	width: 100%;
}
:deep(.el-slider .el-input-number){
	width: auto;
}
</style>
