<template>
	<div class="sys-onlineUser-container">
		<el-drawer v-model="state.isVisible" size="35%">
			<template #header>
				<div style="color: #fff">
					<el-icon size="16" style="margin-right: 3px; display: inline; vertical-align: middle"> <ele-UserFilled /> </el-icon>
					<span> 在线用户列表</span>
				</div>
			</template>
			<el-card shadow="hover" :body-style="{ padding: '5px 5px 0 5px', display: 'flex', width: '100%', height: '100%', alignItems: 'start' }">
				<el-form :model="state.queryParams" ref="queryForm" :show-message="false" :inlineMessage="true" :label-width="'60px'" style="flex: 1 1 0%">
					<el-row :gutter="10">
						<el-col class="mb5" :xs="24" :sm="12" :md="8" :lg="8" :xl="6">
							<el-form-item label="账号" prop="userName">
								<el-input v-model="state.queryParams.userName" placeholder="账号" clearable @keyup.enter.native="handleQuery(true)" />
							</el-form-item>
						</el-col>
						<el-col class="mb5" :xs="24" :sm="12" :md="8" :lg="8" :xl="6">
							<el-form-item label="姓名" prop="realName">
								<el-input v-model="state.queryParams.realName" placeholder="姓名" clearable @keyup.enter.native="handleQuery(true)" />
							</el-form-item>
						</el-col>
					</el-row>
				</el-form>

				<el-divider style="height: calc(100% - 5px); margin: 0 10px" direction="vertical" />

				<el-row>
					<el-col>
						<el-button-group>
							<el-button type="primary" icon="ele-Search" @click="handleQuery(true)" :loading="options.loading"> 查询 </el-button>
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
					<template #row_buttons="{ row }">
						<el-tooltip content="发送消息" placement="top">
							<el-button icon="ele-Position" text type="primary" @click="openSendMessage(row)"> </el-button>
						</el-tooltip>
						<el-tooltip content="强制下线" placement="top">
							<el-button icon="ele-CircleCloseFilled" text type="danger" v-auth="'sysOnlineUser:forceOffline'" @click="forceOffline(row)"> </el-button>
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
		</el-drawer>

		<SendMessage ref="sendMessageRef" title="发送消息" />
	</div>
</template>

<script lang="ts" setup>
import { onMounted, reactive, ref } from 'vue';
import { ElMessageBox, ElNotification } from 'element-plus';
import { throttle } from 'lodash-es';
import { signalR } from './signalR';
import { VxeGridInstance, VxePagerEvents, VxePagerDefines } from 'vxe-table';
import { useVxeTable } from '/@/hooks/vxeTableOptionsHook';

import SendMessage from '/@/views/system/onlineUser/component/sendMessage.vue';

import { getAPI, clearAccessTokens } from '/@/utils/axios-utils';
import { SysOnlineUserApi, SysAuthApi } from '/@/api-services/api';
import { SysOnlineUser } from '/@/api-services/models';

const xGrid = ref<VxeGridInstance>();
const sendMessageRef = ref<InstanceType<typeof SendMessage>>();
const state = reactive({
	isVisible: false,
	queryParams: {
		userName: undefined,
		realName: undefined,
	},
	tableParams: {
		page: 1,
		pageSize: 50,
		field: 'id', // 默认的排序字段
		order: 'aes', // 排序方向
		descStr: 'desc', // 降序排序的关键字符
		total: 0 as any,
	},
	onlineUserList: [] as Array<SysOnlineUser>, // 在线用户列表
	lastUserState: {
		online: false,
		realName: '',
	}, // 最后接收的用户变更状态信息
});

// 表格参数配置
const options = useVxeTable<SysOnlineUser>({
	id: 'sysOnlineUser',
	name: '在线用户',
	columns: [
		// { type: 'checkbox', width: 40, fixed: 'left' },
		{ type: 'seq', title: '序号', width: 50, fixed: 'left' },
		{ field: 'userName', title: '账号', minWidth: 110, showOverflow: 'tooltip' },
		{ field: 'realName', title: '姓名', minWidth: 110, showOverflow: 'tooltip' },
		{ field: 'ip', title: 'IP地址', minWidth: 100, showOverflow: 'tooltip' },
		{ field: 'browser', title: '浏览器', minWidth: 160, showOverflow: 'tooltip' },
		// { field: 'connectionId', title: '连接Id', minWidth: 160, showOverflow: 'tooltip', sortable: true },
		{ field: 'time', title: '登录时间', minWidth: 120, showOverflow: 'tooltip' },
		{ title: '操作', fixed: 'right', width: 100, showOverflow: true, slots: { default: 'row_buttons' } },
	],
	enableExport: true,
	searchCallback: () => handleQuery(),
	queryAllCallback: () => fetchData({ pageSize: 99999 }),
});

// 页面初始化
onMounted(async () => {
	// 在线用户列表
	signalR.off('OnlineUserList');
	signalR.on('OnlineUserList', (data: any) => {
		state.onlineUserList = data.userList;
		state.lastUserState = {
			online: data.online,
			realName: data.realName,
		};
		notificationThrottle();
	});
	// 强制下线
	signalR.off('ForceOffline');
	signalR.on('ForceOffline', async (data: any) => {
		console.log('强制下线', data);
		await signalR.stop();

		await getAPI(SysAuthApi).apiSysAuthLogoutPost();
		clearAccessTokens();
	});
});

// 通知提示节流
const notificationThrottle = throttle(
	function () {
		ElNotification({
			title: '提示',
			message: `${state.lastUserState.online ? `【${state.lastUserState.realName}】上线了` : `【${state.lastUserState.realName}】离开了`}`,
			type: `${state.lastUserState.online ? 'info' : 'error'}`,
			position: 'bottom-right',
		});
	},
	3000,
	{
		leading: true,
		trailing: false,
	}
);

// 打开页面
const openDrawer = () => {
	state.isVisible = true;
	handleQuery();
};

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
	return getAPI(SysOnlineUserApi).apiSysOnlineUserPagePost(params);
};

// 重置操作
const resetQuery = () => {
	state.queryParams.userName = undefined;
	state.queryParams.realName = undefined;
	handleQuery();
};

// 发送消息
const openSendMessage = (row: any) => {
	sendMessageRef.value?.openDialog(row);
};

// 强制下线
const forceOffline = async (row: any) => {
	ElMessageBox.confirm(`确定踢掉账号：【${row.realName}】?`, '提示', {
		confirmButtonText: '确定',
		cancelButtonText: '取消',
		type: 'warning',
	})
		.then(async () => {
			await signalR.send('ForceOffline', { connectionId: row.connectionId }).catch(function (err: any) {
				console.log(err);
			});
		})
		.catch(() => {});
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

// 导出对象
defineExpose({ openDrawer });
</script>

<style lang="scss" scoped>
:deep(.el-drawer__body) {
	padding: 5px;
	display: flex;
	flex-direction: column;
	height: 100%;
}
.full-table {
	flex: 1;

	:deep(.el-card__body) {
		height: 100%;
		display: flex;
		flex-direction: column;
	}
}
</style>
