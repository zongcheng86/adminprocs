<template>
	<div class="sysLdap-container">
		<el-card shadow="hover" :body-style="{ padding: '5px 5px 0 5px', display: 'flex', width: '100%', height: '100%', alignItems: 'start' }">
			<el-form :model="state.queryParams" ref="queryForm" :show-message="false" :inlineMessage="true" label-width="auto" style="flex: 1 1 0%">
				<el-row :gutter="10">
					<el-col class="mb5" :xs="24" :sm="12" :md="8" :lg="6" :xl="6">
						<el-form-item label="关键字">
							<el-input v-model="state.queryParams.searchKey" placeholder="请输入模糊查询关键字" clearable @keyup.enter.native="handleQuery(true)" />
						</el-form-item>
					</el-col>
				</el-row>
			</el-form>

			<el-divider style="height: calc(100% - 5px); margin: 0 10px" direction="vertical" />

			<el-row>
				<el-col>
					<el-button-group>
						<el-button type="primary" icon="ele-Search" @click="handleQuery(true)" v-auth="'sysLdap:page'" :loading="options.loading"> 查询 </el-button>
						<el-button icon="ele-Refresh" @click="resetQuery" :loading="options.loading"> 重置 </el-button>
					</el-button-group>
					<el-button icon="ele-Filter" type="primary" :loading="options.loading" @click="state.visible = true" v-auth="'sysLdap:page'" style="margin-left: 12px"> 高级查询</el-button>
				</el-col>
			</el-row>
		</el-card>

		<el-dialog v-model="state.visible" :width="600" draggable overflow>
			<template #header>
				<div style="color: #fff">
					<el-icon size="16" style="margin-right: 3px; display: inline; vertical-align: middle"> <ele-Filter /> </el-icon>
					<span>高级查询</span>
				</div>
			</template>
			<el-form :model="state.queryParams" ref="formRef" label-width="auto" style="height: 300px">
				<el-row :gutter="10">
					<el-col :xs="24" :sm="12" :md="12" :lg="12" :xl="12" class="mb8">
						<el-form-item label="主机">
							<el-input v-model="state.queryParams.host" clearable placeholder="请输入主机" @keyup.enter.native="handleQuery(true)" />
						</el-form-item>
					</el-col>
				</el-row>
			</el-form>
			<template #footer>
				<div class="filter-dialog-footer">
					<el-text type="danger"></el-text>
					<el-button icon="ele-Close" type="info" :loading="options.loading" @click="state.visible = false">关闭</el-button>
					<el-button icon="ele-Search" type="primary" :loading="options.loading" @click="handleQuery(true)">查询</el-button>
					<el-button icon="ele-RefreshRight" type="primary" :loading="options.loading" @click="resetQueryFliter">重置</el-button>
				</div>
			</template>
		</el-dialog>

		<el-card class="full-table" shadow="hover" style="margin-top: 5px">
			<vxe-grid ref="xGrid" class="xGrid-style" v-bind="options" @sort-change="sortChange">
				<template #toolbar_buttons>
					<el-button type="primary" icon="ele-Plus" @click="handleAdd" v-auth="'sysLdap:add'"> 新增 </el-button>
				</template>
				<template #toolbar_tools> </template>
				<template #empty>
					<el-empty :image-size="200" />
				</template>
				<template #row_status="{ row }">
					<el-tag v-if="row.status === 1">启用</el-tag>
					<el-tag v-else type="danger">禁用</el-tag>
				</template>
				<template #row_record="{ row }">
					<ModifyRecord :data="row" />
				</template>
				<template #row_buttons="{ row }">
					<el-tooltip content="编辑" placement="top">
						<el-button icon="ele-Edit" text type="primary" v-auth="'sysLdap:update'" @click="handleEdit(row)"> </el-button>
					</el-tooltip>
					<el-tooltip content="删除" placement="top">
						<el-button icon="ele-Delete" text type="danger" v-auth="'sysLdap:delete'" @click="handleDelete(row)"> </el-button>
					</el-tooltip>
					<el-button icon="ele-Refresh" text type="danger" v-auth="'sysLdap:syncUser'" @click="handleSync(row)">同步域账户</el-button>
				</template>
				<template #pager>
					<vxe-pager
						:loading="options.loading"
						v-model:current-page="state.tableParams.page"
						v-model:page-size="state.tableParams.pageSize"
						:total="state.tableParams.total"
						@page-change="pageChange"
					/>
				</template>
			</vxe-grid>
		</el-card>

		<PrintDialog ref="printRef" :title="state.title" @reloadTable="handleQuery" />
		<EditDialog ref="editRef" :title="state.title" @handleQuery="handleQuery" />
	</div>
</template>

<script lang="ts" setup name="sysLdap">
import { defineAsyncComponent, ref, reactive, onMounted } from 'vue';
import { ElMessageBox, ElMessage } from 'element-plus';
import { auth, auths } from '/@/utils/authFunction';
import { VxeGridInstance, VxePagerEvents, VxePagerDefines } from 'vxe-table';
import { useVxeTable } from '/@/hooks/vxeTableOptionsHook';

import ModifyRecord from '/@/components/table/modifyRecord.vue';

import { getAPI } from '/@/utils/axios-utils';
import { SysLdapApi } from '/@/api-services';
import { SysLdap } from '/@/api-services/models';

// 异步引用组件
const PrintDialog = defineAsyncComponent(() => import('/@/views/system/print/component/hiprint/preview.vue'));
const EditDialog = defineAsyncComponent(() => import('/@/views/system/ldap/component/editLdap.vue'));

const xGrid = ref<VxeGridInstance>();
const editRef = ref<InstanceType<typeof EditDialog>>();
const printRef = ref<InstanceType<typeof PrintDialog>>();
const state = reactive({
	queryParams: {
		searchKey: '',
		host: '',
	},
	tableParams: {
		page: 1,
		pageSize: 50,
		field: 'id', // 默认的排序字段
		order: 'aes', // 排序方向
		descStr: 'desc', // 降序排序的关键字符
		total: 0 as any,
	},
	visible: false,
	title: '',
});

// 表格参数配置
const options = useVxeTable<SysLdap>({
	id: 'sysLdap',
	name: '系统域登录信息配置',
	columns: [
		// { type: 'checkbox', width: 40, fixed: 'left' },
		{ type: 'seq', title: '序号', width: 50, fixed: 'left' },
		{ field: 'host', title: '主机', minWidth: 120, showOverflow: 'tooltip' },
		{ field: 'port', title: '端口', minWidth: 90, showOverflow: 'tooltip' },
		{ field: 'baseDn', title: '用户搜索基准', minWidth: 140, showOverflow: 'tooltip' },
		{ field: 'bindDn', title: '绑定DN', minWidth: 140, showOverflow: 'tooltip' },
		{ field: 'authFilter', title: '用户过滤规则', minWidth: 140, showOverflow: 'tooltip' },
		{ field: 'version', title: 'Ldap版本', minWidth: 120, showOverflow: 'tooltip' },
		{ field: 'status', title: '状态', width: 80, showOverflow: 'tooltip', slots: { default: 'row_status' } },
		{ field: '', title: '修改记录', width: 100, showOverflow: 'tooltip', slots: { default: 'row_record' } },
		{ title: '操作', fixed: 'right', width: 200, showOverflow: true, slots: { default: 'row_buttons' }, visible: auths(['sysLdap:update', 'sysLdap:delete', 'sysLdap:syncUser']) },
	],
	searchCallback: () => handleQuery(),
	queryAllCallback: () => fetchData({ pageSize: 99999 }),
});

// 页面初始化
onMounted(async () => {
	await handleQuery();
});

// 查询操作
const handleQuery = async (reset = false) => {
	if (!auth('sysLdap:page')) return;
	options.loading = true;
	if (reset) state.tableParams.page = 1;
	var res = await fetchData(null);
	xGrid.value?.loadData(res.data.result?.items ?? []);
	state.tableParams.total = res.data.result?.total;
	options.loading = false;
};

// 获取数据
const fetchData = async (tableParams: any) => {
	let params = Object.assign(state.queryParams, state.tableParams, tableParams);
	return getAPI(SysLdapApi).apiSysLdapPagePost(params);
};

// 重置操作
const resetQuery = async () => {
	state.queryParams.searchKey = '';
	await handleQuery(true);
};

// 重置高级查询
const resetQueryFliter = async () => {
	state.queryParams.host = '';
	await handleQuery(true);
};

// 改变页码序号或页面容量
const pageChange: VxePagerEvents.PageChange = async ({ currentPage, pageSize }: VxePagerDefines.PageChangeEventParams) => {
	state.tableParams.page = currentPage;
	state.tableParams.pageSize = pageSize;
	await handleQuery();
};

// 列排序
const sortChange = async (options: any) => {
	state.tableParams.field = options.field;
	state.tableParams.order = options.order;
	await handleQuery();
};

// 打开新增页面
const handleAdd = () => {
	state.title = '添加系统域登录信息配置';
	editRef.value?.showDialog({ status: 1 });
};

// 打开编辑页面
const handleEdit = (row: any) => {
	state.title = '编辑系统域登录信息配置';
	editRef.value?.showDialog(row);
};

// 删除
const handleDelete = (row: any) => {
	ElMessageBox.confirm(`确定要删除吗?`, '提示', {
		confirmButtonText: '确定',
		cancelButtonText: '取消',
		type: 'warning',
	})
		.then(async () => {
			await getAPI(SysLdapApi).apiSysLdapDeletePost(row);
			await handleQuery();
			ElMessage.success('删除成功');
		})
		.catch(() => {});
};

// 同步域账户
const handleSync = (row: any) => {
	ElMessageBox.confirm(`确定要删除域登录信息配置：【${row.host}】?`, '提示', {
		confirmButtonText: '确定',
		cancelButtonText: '取消',
		type: 'warning',
	})
		.then(async () => {
			await getAPI(SysLdapApi).apiSysLdapSyncUserPost({ id: row.id });
			handleQuery();
			ElMessage.success('删除成功');
		})
		.catch(() => {});
};

// 打开打印页面
const handlePrint = async (row: any) => {
	state.title = '打印系统域登录信息配置表';
};
</script>

<style lang="scss" scoped>
:deep(.el-input),
:deep(.el-select),
:deep(.el-input-number) {
	width: 100%;
}
:deep(.xGrid-style .vxe-body--row.warning-row) {
	background-color: var(--el-color-warning-light-9);
}
:deep(.xGrid-style .vxe-body--row.success-row) {
	background-color: var(--el-color-success-light-9);
}
</style>
