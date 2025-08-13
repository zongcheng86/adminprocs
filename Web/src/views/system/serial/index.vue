<template>
	<div class="sysSerial-container">
		<el-card shadow="hover" :body-style="{ padding: '5px', display: 'flex', width: '100%', height: '100%', alignItems: 'start' }">
			<el-form :model="state.queryParams" ref="queryForm" :show-message="false" :inlineMessage="true" label-width="auto" style="flex: 1 1 0%">
				<el-row :gutter="10">
					<el-col class="mb5" :sm="12" :md="8" :lg="6" :xl="6">
						<el-form-item label="使用分类" prop="type">
							<g-sys-dict v-model="state.queryParams.type" :code="'SerialTypeEnum'" render-as="select" clearable @keyup.enter.native="handleQuery(false)" />
						</el-form-item>
					</el-col>
					<el-col class="mb5" :sm="12" :md="8" :lg="6" :xl="6">
						<el-form-item label="状态" prop="status">
							<g-sys-dict v-model="state.queryParams.status" :code="'StatusEnum'" render-as="select" clearable @keyup.enter.native="handleQuery(false)" />
						</el-form-item>
					</el-col>
				</el-row>
			</el-form>
			<el-divider style="height: calc(100% - 5px); margin: 0 10px" direction="vertical" />
			<el-row>
				<el-col>
					<el-button-group>
						<el-button type="primary" icon="ele-Search" @click="handleQuery(false)" v-auth="'sysSerial/page'"> 查询 </el-button>
						<el-button icon="ele-Refresh" @click="resetQuery"> 重置 </el-button>
					</el-button-group>
				</el-col>
			</el-row>
		</el-card>

		<vxe-card class="full-height" style="margin-top: 5px">
			<vxe-grid ref="xGrid" class="xGrid-style" v-bind="options" v-on="gridEvents">
				<template #toolbar_buttons>
					<el-button type="primary" icon="ele-Plus" @click="handleAdd" v-auth="'sysSerial/add'"> 新增 </el-button>
				</template>
				<template #toolbar_tools></template>
				<template #empty><el-empty :image-size="200" /></template>
				<template #row_record="{ row }"><ModifyRecord :data="row" /></template>
				<template #row_expy="{ row, $index }">
					{{ commonFun.dateFormatYMDHMS(row, $index, row.expy) }}
				</template>
				<template #row_type="{ row, $index }">
					<g-sys-dict v-model="row.type" :code="'SerialTypeEnum'" />
				</template>
				<template #row_resetInterval="{ row, $index }">
					<g-sys-dict v-model="row.resetInterval" :code="'ResetIntervalEnum'" />
				</template>
				<template #row_status="{ row, $index }">
					<el-switch v-model="row.status" :active-value="1" :inactive-value="2" disabled />
				</template>
				<template #row_buttons="{ row }">
					<el-button icon="ele-Delete" size="small" text type="danger" @click="handleDelete(row)" v-auth="'sysSerial/delete'">删除</el-button>
					<el-button icon="ele-Edit" size="small" text type="primary" @click="handleEdit(row)" v-auth="'sysSerial/update'">编辑</el-button>
					<el-button icon="ele-Warning" size="small" text type="primary" @click="handleDetail(row)" v-auth="'sysSerial/detail'">详情</el-button>
				</template>
			</vxe-grid>
		</vxe-card>

		<EditSerial ref="editSerialRef" :title="state.title" @handleQuery="handleQuery" />
	</div>
</template>

<!-- 流水号 -->
<script lang="ts" setup name="sysSerial">
import { onMounted, reactive, ref } from 'vue';
import { ElMessageBox, ElMessage } from 'element-plus';
import { VxeGridInstance, VxeGridListeners, VxeGridPropTypes } from 'vxe-table';
import { useVxeTable } from '/@/hooks/useVxeTableOptionsHook';
import commonFunction from '/@/utils/commonFunction';
import { Local } from '/@/utils/storage';
import { useI18n } from 'vue-i18n';

import ModifyRecord from '/@/components/table/modifyRecord.vue';
import EditSerial from './component/editSerial.vue';

import { getAPI } from '/@/utils/axios-utils';
import { SysSerialApi } from '/@/api-services/system/api';
import { PageSerialInput, PageSerialOutput } from '/@/api-services/system/models';

const i18n = useI18n();
const commonFun = commonFunction();
const xGrid = ref<VxeGridInstance>();
const editSerialRef = ref<InstanceType<typeof EditSerial>>();
const state = reactive({
	queryParams: {} as PageSerialInput,
	showAdvanceQueryUI: false,
	localPageParam: {
		pageSize: 20 as number,
		defaultSort: { field: 'id', order: 'asc', descStr: 'desc' },
	},
	visible: false,
	title: '',
});

// 本地存储参数
const localPageParamKey = 'localPageParam:sysSerial';
// 表格参数配置
const options = useVxeTable<PageSerialOutput>(
	{
		id: 'sysSerial',
		name: '流水号',
		columns: [
			// { type: 'checkbox', width: 40, fixed: 'left' },
			// { field: 'seq', type: 'seq', title: '序号', width: 60, fixed: 'left' },
			{ field: 'seq', title: '序列号', minWidth: 80, showOverflow: 'tooltip' },
			{ field: 'expy', title: '有效期', minWidth: 150, showOverflow: 'tooltip', slots: { default: 'row_expy' } },
			{ field: 'type', title: '使用分类', minWidth: 150, showOverflow: 'tooltip', slots: { default: 'row_type' } },
			{ field: 'resetInterval', title: '重置间隔', minWidth: 120, showOverflow: 'tooltip', slots: { default: 'row_resetInterval' } },
			{ field: 'formater', title: '表达式', minWidth: 220, showOverflow: 'tooltip' },
			{ field: 'min', title: '最小值', minWidth: 80, showOverflow: 'tooltip' },
			{ field: 'max', title: '最大值', minWidth: 150, showOverflow: 'tooltip' },
			{ field: 'orderNo', title: '排序', minWidth: 100, sortable: true, showOverflow: 'tooltip' },
			{ field: 'status', title: '状态', minWidth: 100, showOverflow: 'tooltip', slots: { default: 'row_status' } },
			{ field: 'remark', title: '备注', minWidth: 150, showOverflow: 'tooltip' },
			{ field: 'record', title: '修改记录', width: 100, showOverflow: 'tooltip', slots: { default: 'row_record' } },
			{ field: 'buttons', title: '操作', fixed: 'right', width: 200, showOverflow: true, slots: { default: 'row_buttons' } },
		],
	},
	// vxeGrid配置参数(此处可覆写任何参数)，参考vxe-table官方文档
	{
		// 代理配置
		proxyConfig: { autoLoad: false, ajax: { query: ({ page, sort }) => handleQueryApi(page, sort) } },
		// 排序配置
		sortConfig: { defaultSort: Local.get(localPageParamKey)?.defaultSort || state.localPageParam.defaultSort },
		// 分页配置
		pagerConfig: { pageSize: Local.get(localPageParamKey)?.pageSize || state.localPageParam.pageSize },
		// 导入配置
		// importConfig: { remote: true, importMethod: (options: any) => handleImport(options), slots: { top: 'import_sysSerial' } },
		// 工具栏配置
		toolbarConfig: { import: false, export: true },
	}
);

// 页面初始化
onMounted(async () => {
	state.localPageParam = Local.get(localPageParamKey) || state.localPageParam;
	handleQuery(true);
});

// 查询api
const handleQueryApi = (page: VxeGridPropTypes.ProxyAjaxQueryPageParams, sort: VxeGridPropTypes.ProxyAjaxQuerySortCheckedParams) => {
	const params = Object.assign(state.queryParams, { page: page.currentPage, pageSize: page.pageSize, field: sort.field, order: sort.order, descStr: 'desc' }) as PageSerialInput;
	return getAPI(SysSerialApi).apiSysSerialPagePost(params);
};

// 查询操作
const handleQuery = async (reset = false) => {
	options.loading = true;
	reset ? await xGrid.value?.commitProxy('reload') : await xGrid.value?.commitProxy('query');
	options.loading = false;
};

// 重置操作
const resetQuery = async () => {
	state.queryParams.type = undefined;
	state.queryParams.status = undefined;
	await xGrid.value?.commitProxy('reload');
};

// 打开新增页面
const handleAdd = () => {
	state.title = '添加流水号'; // i18n.t('message.list.addPosition');
	editSerialRef.value?.openDialog({ status: 1, orderNo: 100 });
};

// 打开编辑页面
const handleEdit = async (row: any) => {
	state.title = '编辑流水号'; //i18n.t('message.list.editPosition');
	editSerialRef.value?.openDialog(row);
};

// 打开详情页面
const handleDetail = async (row: any) => {
	state.title = '流水号详情'; //i18n.t('message.list.editPosition');
	editSerialRef.value?.openDialog(row);
};

// 删除
const handleDelete = (row: any) => {
	ElMessageBox.confirm(i18n.t('message.list.confirmDeletePosition', { name: row.name }), i18n.t('message.list.hint'), {
		confirmButtonText: i18n.t('message.list.confirmButtonText'),
		cancelButtonText: i18n.t('message.list.cancelButtonText'),
		type: 'warning',
	})
		.then(async () => {
			await getAPI(SysSerialApi).apiSysSerialDeletePost({ id: row.id });
			handleQuery();
			ElMessage.success(i18n.t('message.list.successDelete'));
		})
		.catch(() => {});
};

// 表格事件
const gridEvents: VxeGridListeners<PageSerialOutput> = {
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
</script>

<style scoped>
:deep(.el-card) {
	overflow: visible !important;
}
.full-height {
	display: flex;
	flex-direction: column;
	height: calc(100% - 40px);
}
</style>
