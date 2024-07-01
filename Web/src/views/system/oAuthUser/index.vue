<template>
	<div class="sysOAuthUser-container" v-loading="options.loading">
		<el-card shadow="hover" :body-style="{ padding: '5px 5px 0 5px', display: 'flex', width: '100%', height: '100%', alignItems: 'start' }">
			<el-form :model="state.queryParams" ref="queryForm" :show-message="false" :inlineMessage="true" :label-width="'60px'" style="flex: 1 1 0%">
				<el-row :gutter="10">
					<el-col class="mb5" :xs="24" :sm="12" :md="8" :lg="6" :xl="6">
						<el-form-item label="微信昵称" prop="nickName">
							<el-input v-model="state.queryParams.nickName" placeholder="微信昵称" clearable @keyup.enter.native="handleQuery(true)" />
						</el-form-item>
					</el-col>
					<el-col class="mb5" :xs="24" :sm="12" :md="8" :lg="6" :xl="6">
						<el-form-item label="手机号码" prop="mobile">
							<el-input v-model="state.queryParams.mobile" placeholder="手机号码" clearable @keyup.enter.native="handleQuery(true)" />
						</el-form-item>
					</el-col>
				</el-row>
			</el-form>

			<el-divider style="height: calc(100% - 5px); margin: 0 10px" direction="vertical" />

			<el-row>
				<el-col>
					<el-button-group>
						<el-button type="primary" icon="ele-Search" @click="handleQuery(true)" v-auth="'sysOAuthUser:page'" :loading="options.loading"> 查询 </el-button>
						<el-button icon="ele-Refresh" @click="resetQuery" :loading="options.loading"> 重置 </el-button>
					</el-button-group>
				</el-col>
			</el-row>
		</el-card>

		<el-card class="full-table" shadow="hover" style="margin-top: 5px">
			<vxe-grid ref="xGrid" class="xGrid-style" v-bind="options" @sort-change="sortChange">
				<template #toolbar_buttons> </template>
				<template #toolbar_tools> </template>
				<template #empty>
					<el-empty :image-size="200" />
				</template>
				<template #row_platformType="{ row }">
					<el-tag v-if="row.platformType === 1"> 微信公众号 </el-tag>
					<el-tag v-else-if="row.platformType === 2"> 微信小程序 </el-tag>
					<el-tag v-else-if="row.platformType === 3"> QQ </el-tag>
					<el-tag v-else-if="row.platformType === 4"> Alipay </el-tag>
					<el-tag v-else-if="row.platformType === 5"> Gitee </el-tag>
					<el-tag v-else> 未知 </el-tag>
				</template>
				<template #row_avatar="{ row }">
					<el-avatar :src="row.avatar" :size="24" style="vertical-align: middle" />
				</template>
				<template #row_sex="{ row }">
					<el-tag v-if="row.sex === 0">男</el-tag>
					<el-tag v-else type="danger">女</el-tag>
				</template>
				<template #row_record="{ row }">
					<ModifyRecord :data="row" />
				</template>
				<template #row_buttons="{ row }">
					<el-tooltip content="编辑" placement="top">
						<el-button icon="ele-Edit" size="small" text type="primary" @click="handleEdit(row)" v-auth="'sysOAuthUser:update'" :disabled="row.status === 1" />
					</el-tooltip>
					<el-tooltip content="删除" placement="top">
						<el-button icon="ele-Delete" size="small" text type="danger" @click="handleDelete(row)" v-auth="'sysOAuthUser:delete'" :disabled="row.status === 1" />
					</el-tooltip>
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

		<EditOAuthUser ref="editOAuthUserRef" :title="state.title" @handleQuery="handleQuery" />
	</div>
</template>

<script lang="ts" setup name="sysOAuthUser">
import { onMounted, reactive, ref } from 'vue';
import { ElMessageBox, ElMessage } from 'element-plus';
import { auth } from '/@/utils/authFunction';
import { VxeGridInstance, VxePagerEvents, VxePagerDefines } from 'vxe-table';
import { useVxeTable } from '/@/hooks/vxeTableOptionsHook';

import EditOAuthUser from '/@/views/system/oAuthUser/component/editOAuthUser.vue';
import ModifyRecord from '/@/components/table/modifyRecord.vue';

import { getAPI } from '/@/utils/axios-utils';
import { SysOAuthUserApi } from '/@/api-services/api';
import { SysOAuthUser } from '/@/api-services/models';

const xGrid = ref<VxeGridInstance>();
const editOAuthUserRef = ref<InstanceType<typeof EditOAuthUser>>();
const state = reactive({
	queryParams: {
		nickName: undefined,
		mobile: undefined,
	},
	tableParams: {
		page: 1,
		pageSize: 50,
		field: 'id', // 默认的排序字段
		order: 'aes', // 排序方向
		descStr: 'desc', // 降序排序的关键字符
		total: 0 as any,
	},
	title: '',
});

// 表格参数配置
const options = useVxeTable<SysOAuthUser>({
	id: 'weChatUser',
	name: '三方账号',
	columns: [
		// { type: 'checkbox', width: 40, fixed: 'left' },
		{ type: 'seq', title: '序号', width: 60, fixed: 'left' },
		{ field: 'openId', title: 'OpenId', minWidth: 200, showOverflow: 'tooltip' },
		{ field: 'unionId', title: 'UnionId', minWidth: 200, showOverflow: 'tooltip' },
		{ field: 'platformType', title: '平台类型', minWidth: 110, showOverflow: 'tooltip', slots: { default: 'row_platformType' } },
		{ field: 'nickName', title: '昵称', minWidth: 160, showOverflow: 'tooltip' },
		{ field: 'avatar', title: '头像', minWidth: 70, slots: { default: 'row_avatar' } },
		{ field: 'mobile', title: '手机号码', minWidth: 160, showOverflow: 'tooltip' },
		{ field: 'sex', title: '性别', minWidth: 60, showOverflow: 'tooltip', slots: { default: 'row_sex' } },
		{ field: 'city', title: '城市', minWidth: 150, showOverflow: 'tooltip' },
		{ field: 'province', title: '省', minWidth: 120, showOverflow: 'tooltip' },
		{ field: 'country', title: '国家', minWidth: 150, showOverflow: 'tooltip' },
		{ title: '操作', fixed: 'right', width: 100, showOverflow: true, slots: { default: 'row_buttons' } },
	],
	enableExport: auth('sysOAuthUser:export'),
	searchCallback: () => handleQuery(),
	queryAllCallback: () => fetchData({ pageSize: 99999 }),
});

// 页面初始化
onMounted(async () => {
	await handleQuery();
});

// 查询操作
const handleQuery = async (reset = false) => {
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
	return getAPI(SysOAuthUserApi).apiSysOAuthUserPagePost(params);
};

// 重置操作
const resetQuery = () => {
	state.queryParams.nickName = undefined;
	state.queryParams.mobile = undefined;
	handleQuery(true);
};

// 改变页码序号或页面容量
const pageChange: VxePagerEvents.PageChange = ({ currentPage, pageSize }: VxePagerDefines.PageChangeEventParams) => {
	state.tableParams.page = currentPage;
	state.tableParams.pageSize = pageSize;
	handleQuery();
};

// 列排序
const sortChange = (options: any) => {
	state.tableParams.field = options.field;
	state.tableParams.order = options.order;
	handleQuery();
};

// 打开编辑页面
const handleEdit = (row: any) => {
	state.title = '编辑微信账号';
	editOAuthUserRef.value?.openDialog(row);
};

// 删除
const handleDelete = (row: any) => {
	ElMessageBox.confirm(`确定删除三方账号：【${row.nickName}】?`, '提示', {
		confirmButtonText: '确定',
		cancelButtonText: '取消',
		type: 'warning',
	})
		.then(async () => {
			await getAPI(SysOAuthUserApi).apiSysOAuthUserDeletePost({ id: row.id });
			handleQuery();
			ElMessage.success('删除成功');
		})
		.catch(() => {});
};
</script>
