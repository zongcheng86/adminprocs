<template>
	<div class="sys-oplog-container" v-loading="options.loading">
		<el-card shadow="hover" :body-style="{ padding: '5px 5px 0 5px', display: 'flex', width: '100%', height: '100%', alignItems: 'start' }">
			<el-form :model="state.queryParams" ref="queryForm" :show-message="false" :inlineMessage="true" :label-width="'60px'" style="flex: 1 1 0%">
				<el-row :gutter="10">
					<el-col class="mb5" :xs="24" :sm="12" :md="8" :lg="6" :xl="6">
						<el-form-item label="开始时间" prop="name">
							<el-date-picker v-model="state.queryParams.startTime" type="datetime" placeholder="开始时间" :shortcuts="shortcuts" />
						</el-form-item>
					</el-col>
					<el-col class="mb5" :xs="24" :sm="12" :md="8" :lg="6" :xl="6">
						<el-form-item label="结束时间" prop="code">
							<el-date-picker v-model="state.queryParams.endTime" type="datetime" placeholder="结束时间" :shortcuts="shortcuts" />
						</el-form-item>
					</el-col>
					<el-col class="mb5" :xs="24" :sm="12" :md="8" :lg="6" :xl="6">
						<el-form-item label="显示名称" prop="displayTitle">
							<el-input v-model="state.queryParams.displayTitle" clearable placeholder="显示名称" @keyup.enter.native="handleQuery(true)" />
						</el-form-item>
					</el-col>
					<el-col class="mb5" :xs="24" :sm="12" :md="8" :lg="6" :xl="6">
						<el-form-item label="操作人" prop="realName">
							<el-input v-model="state.queryParams.realName" clearable placeholder="操作人" @keyup.enter.native="handleQuery(true)" />
						</el-form-item>
					</el-col>
				</el-row>
			</el-form>

			<el-divider style="height: calc(100% - 5px); margin: 0 10px" direction="vertical" />

			<el-row>
				<el-col>
					<el-button-group>
						<el-button type="primary" icon="ele-Search" @click="handleQuery(true)" v-auth="'sysOplog:page'" :loading="options.loading"> 查询 </el-button>
						<el-button icon="ele-Refresh" @click="resetQuery" :loading="options.loading"> 重置 </el-button>
					</el-button-group>
				</el-col>
			</el-row>
		</el-card>

		<el-card class="full-table" shadow="hover" style="margin-top: 5px">
			<vxe-grid ref="xGrid" class="xGrid-style" v-bind="options" @cell-dblclick="handleView" @sort-change="sortChange">
				<template #toolbar_buttons>
					<el-button icon="ele-DeleteFilled" type="danger" @click="handleClear" v-auth="'sysOplog:clear'"> 清空 </el-button>
				</template>
				<template #toolbar_tools> </template>
				<template #empty>
					<el-empty :image-size="200" />
				</template>
				<template #row_logLevel="{ row }">
					<el-tag v-if="row.logLevel === 1">调试</el-tag>
					<el-tag v-else-if="row.logLevel === 2">消息</el-tag>
					<el-tag v-else-if="row.logLevel === 3">警告</el-tag>
					<el-tag v-else-if="row.logLevel === 4">错误</el-tag>
					<el-tag v-else>其他</el-tag>
				</template>
				<template #row_status="{ row }">
					<el-tag v-if="row.status === '200'" type="success">成功</el-tag>
					<el-tag v-else type="danger">失败</el-tag>
				</template>
				<template #row_buttons="{ row }">
					<el-button icon="ele-InfoFilled" text type="primary" @click="handleView({ row })">详情</el-button>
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

		<el-dialog v-model="state.visible" draggable overflow destroy-on-close>
			<template #header>
				<div style="color: #fff">
					<el-icon size="16" style="margin-right: 3px; display: inline; vertical-align: middle"> <ele-Document /> </el-icon>
					<span> 日志详情 </span>
				</div>
			</template>
			<el-tabs v-model="state.activeTab">
				<el-tab-pane label="日志消息" name="message">
					<el-scrollbar height="calc(100vh - 250px)">
						<pre>{{ state.detail.message }}</pre>
					</el-scrollbar>
				</el-tab-pane>
				<el-tab-pane label="请求参数" name="request" :lazy="true">
					<el-scrollbar height="calc(100vh - 250px)">
						<vue-json-pretty :data="state.detail.requestParam" showLength showIcon showLineNumber showSelectController />
					</el-scrollbar>
				</el-tab-pane>
				<el-tab-pane label="返回内容" name="return" :lazy="true">
					<el-scrollbar height="calc(100vh - 250px)">
						<vue-json-pretty :data="state.detail.returnResult" showLength showIcon showLineNumber showSelectController />
					</el-scrollbar>
				</el-tab-pane>
			</el-tabs>
		</el-dialog>
	</div>
</template>

<script lang="ts" setup name="sysOpLog">
import { onMounted, reactive, ref } from 'vue';
import { ElMessage } from 'element-plus';
import { useDateTimeShortCust } from '/@/hooks/dateTimeShortCust';
import { auth } from '/@/utils/authFunction';
import { VxeGridInstance, VxePagerEvents, VxePagerDefines } from 'vxe-table';
import { useVxeTable } from '/@/hooks/vxeTableOptionsHook';
import VueJsonPretty from 'vue-json-pretty';
import 'vue-json-pretty/lib/styles.css';
import { StringToObj } from '/@/utils/json-utils';

import { getAPI } from '/@/utils/axios-utils';
import { SysLogOpApi } from '/@/api-services/api';
import { SysLogOp } from '/@/api-services/models';

const shortcuts = useDateTimeShortCust();
const xGrid = ref<VxeGridInstance>();
const state = reactive({
	queryParams: {
		startTime: undefined,
		endTime: undefined,
		displayTitle: '',
		realName: '',
	},
	tableParams: {
		page: 1,
		pageSize: 50,
		field: 'id', // 默认的排序字段
		order: 'desc', // 排序方向
		descStr: 'desc', // 降序排序的关键字符
		total: 0 as any,
	},
	visible: false,
	detail: {
		requestParam: undefined,
		returnResult: undefined,
		message: '' as string | null | undefined,
		exception: undefined,
	},
	activeTab: 'message',
});

// 表格参数配置
const options = useVxeTable<SysLogOp>({
	id: 'sysOpLog',
	name: '操作日志',
	columns: [
		// { type: 'checkbox', width: 40 },
		{ type: 'seq', title: '序号', width: 60, fixed: 'left' },
		{ field: 'controllerName', title: '模块名称', minWidth: 120, showOverflow: 'tooltip' },
		{ field: 'displayTitle', title: '显示名称', minWidth: 150, showOverflow: 'tooltip' },
		{ field: 'actionName', title: '方法名称', minWidth: 150, showOverflow: 'tooltip' },
		{ field: 'httpMethod', title: '请求方式', minWidth: 90, showOverflow: 'tooltip' },
		// { field: 'returnResult', title: '返回结果', minWidth: 150, showOverflow: 'tooltip' },
		{ field: 'logLevel', title: '级别', minWidth: 70, showOverflow: 'tooltip', slots: { default: 'row_logLevel' } },
		{ field: 'eventId', title: '事件Id', minWidth: 80, showOverflow: 'tooltip' },
		{ field: 'threadId', title: '线程Id', minWidth: 90, showOverflow: 'tooltip' },
		{ field: 'traceId', title: '请求跟踪Id', minWidth: 150, showOverflow: 'tooltip' },
		{ field: 'account', title: '账号名称', minWidth: 100, showOverflow: 'tooltip' },
		{ field: 'realName', title: '真实姓名', minWidth: 100, showOverflow: 'tooltip' },
		{ field: 'remoteIp', title: 'IP地址', minWidth: 100, showOverflow: 'tooltip' },
		{ field: 'location', title: '登录地点', minWidth: 100, showOverflow: 'tooltip' },
		{ field: 'longitude', title: '经度', minWidth: 100, showOverflow: 'tooltip' },
		{ field: 'latitude', title: '纬度', minWidth: 100, showOverflow: 'tooltip' },
		{ field: 'browser', title: '浏览器', minWidth: 100, showOverflow: 'tooltip' },
		{ field: 'os', title: '操作系统', minWidth: 100, showOverflow: 'tooltip' },
		{ field: 'status', title: '状态', minWidth: 70, showOverflow: 'tooltip', slots: { default: 'row_status' } },
		{ field: 'elapsed', title: '耗时(ms)', minWidth: 100, showOverflow: 'tooltip' },
		// { field: 'exception', title: '异常对象', minWidth: 150, showOverflow: 'tooltip' },
		// { field: 'message', title: '日志消息', minWidth: 160, showOverflow: 'tooltip' },
		{ field: 'logDateTime', title: '日志时间', minWidth: 160, showOverflow: 'tooltip' },
		{ title: '操作', fixed: 'right', width: 100, showOverflow: true, slots: { default: 'row_buttons' } },
	],
	enableExport: auth('sysOplog:export'),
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
	if (state.queryParams.startTime == null) state.queryParams.startTime = undefined;
	if (state.queryParams.endTime == null) state.queryParams.endTime = undefined;
	let params = Object.assign(state.queryParams, state.tableParams, tableParams);
	return getAPI(SysLogOpApi).apiSysLogOpPagePost(params);
};

// 重置操作
const resetQuery = () => {
	state.queryParams.startTime = undefined;
	state.queryParams.endTime = undefined;
	state.queryParams.displayTitle = '';
	state.queryParams.realName = '';
	handleQuery(true);
};

// 清空日志
const handleClear = async () => {
	options.loading = true;
	await getAPI(SysLogOpApi).apiSysLogOpClearPost();
	options.loading = false;
	ElMessage.success('清空成功');
	handleQuery(true);
};

// 查看详情
const handleView = async ({ row }: any) => {
	const { data } = await getAPI(SysLogOpApi).apiSysLogOpDetailIdGet(row.id);
	state.activeTab = 'message';
	state.detail.message = data?.result?.message;
	// 如果请求参数是JSON字符串，则尝试转为JSON对象
	state.detail.requestParam = StringToObj(data?.result?.requestParam);
	state.detail.returnResult = StringToObj(data?.result?.returnResult);
	state.visible = true;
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
</script>

<style lang="scss" scoped>
pre {
	line-height: 20px;
	white-space: pre-wrap;
	white-space: -moz-pre-wrap;
	white-space: -pre-wrap;
	white-space: -o-pre-wrap;
	word-wrap: break-word;
}
</style>
