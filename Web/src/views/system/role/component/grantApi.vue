<template>
	<div class="sys-grantApi-container">
		<el-drawer v-model="state.isVisible" :title="state.drawerTitle" size="50%">
			<el-tabs v-loading="state.loading" v-model="state.selectedTabName" style="margin: 10px">
				<el-tab-pane v-for="(item, i) in state.allApiData" :label="item.groupName" :name="i">
					<template #label>
						<el-icon style="margin-right: 3px; display: inline; vertical-align: middle"><ele-Promotion /></el-icon>
						<span>{{ item.groupName }}</span>
					</template>
					<el-table ref="tableRef" :data="item.apis" style="width: 100%" v-loading="state.loading" border @selection-change="handleSelectionChange" height="calc(100vh - 180px)">
						<el-table-column type="selection" width="55" align="center" />
						<el-table-column type="index" label="序号" width="55" align="center" />
						<el-table-column prop="displayName" label="接口名称" min-width="170" header-align="center" show-overflow-tooltip />
						<el-table-column prop="route" label="路由" min-width="300" header-align="center" show-overflow-tooltip />
						<el-table-column prop="httpMethod" label="请求方式" min-width="80" align="center" show-overflow-tooltip>
							<template #default="scope">
								<el-tag type="primary" v-if="scope.row.httpMethod === 'GET'">GET</el-tag>
								<el-tag type="success" v-else-if="scope.row.httpMethod === 'POST'">POST</el-tag>
								<el-tag type="warning" v-else-if="scope.row.httpMethod === 'PUT'">PUT</el-tag>
								<el-tag type="danger" v-else-if="scope.row.httpMethod === 'DELETE'">DELETE</el-tag>
								<el-tag type="info" v-else>{{ scope.row.httpMethod }}</el-tag>
							</template>
						</el-table-column>
						<el-table-column prop="controllerName" label="控制器" min-width="150" header-align="center" show-overflow-tooltip />
						<!-- <el-table-column prop="actionName" label="方法名" header-align="center" show-overflow-tooltip /> -->
						<!-- <el-table-column prop="groupName" label="分组" min-width="150" header-align="center" show-overflow-tooltip /> -->
					</el-table>
				</el-tab-pane>
			</el-tabs>
			<template #footer>
				<div style="margin-bottom: 20px; margin-right: 20px">
					<el-button @click="cancel">取 消</el-button>
					<el-button type="primary" @click="submit">确认授权接口资源</el-button>
				</div>
			</template>
		</el-drawer>
	</div>
</template>

<script lang="ts" setup>
import { reactive, ref } from 'vue';
import { ElTable } from 'element-plus';

import { getAPI } from '/@/utils/axios-utils';
import { SysCommonApi, SysRoleApi } from '/@/api-services/api';

const tableRef = ref<InstanceType<typeof ElTable>>() as any;

const state = reactive({
	loading: false,
	isVisible: false,
	allApiData: [] as any,
	ownApiList: [] as any,
	roleId: 0,
	selectRow: [] as any,
	drawerTitle: '',
	selectedTabName: 0,
});

// 打开页面
const openDrawer = (row: any) => {
	state.selectedTabName = 0;
	state.roleId = row.id;
	state.drawerTitle = '授权接口资源【' + row.name + '】';
	state.isVisible = true;
	handleQuery();
};

// 查询操作
const handleQuery = async () => {
	// 获取所有接口资源
	state.loading = true;
	var res = await getAPI(SysCommonApi).apiSysCommonApiListGet();
	state.allApiData = res.data.result ?? [];
	state.loading = false;

	// 获取已有接口资源
	state.loading = true;
	var res1 = await getAPI(SysRoleApi).apiSysRoleOwnApiListGet(state.roleId);
	state.ownApiList = res1.data.result ?? [];
	state.loading = false;

	// 初始化多选回显
	if (state.ownApiList.length > 0) {
		for (let index = 0; index < state.ownApiList.length; index++) {
			for (let i = 0; i < state.allApiData.length; i++) {
				var row = state.allApiData[i].apis.find((api: any) => api.route === state.ownApiList[index]);
				if (row != null) {
					if (tableRef && tableRef.value != undefined && tableRef.value[i]) {
						tableRef.value[i]!.toggleRowSelection(row, true);
					}
					break;
				}
			}
		}
	}
};

// 选择变化
const handleSelectionChange = (val: any) => {
	state.selectRow = val;
};

// 取消
const cancel = () => {
	state.isVisible = false;
};

// 授权角色接口资源
const submit = async () => {
	state.ownApiList = [];
	for (let i = 0; i < state.allApiData.length; i++) {
		if (tableRef.value != undefined && tableRef.value[i] && tableRef.value[i]!.getSelectionRows().length > 0) {
			tableRef.value[i]!.getSelectionRows().forEach(function (item: any) {
				state.ownApiList.push(item.route);
			});
		}
	}

	await getAPI(SysRoleApi).apiSysRoleGrantApiPost({ id: state.roleId, apiList: state.ownApiList });
	cancel();
};

// 导出对象
defineExpose({ openDrawer });
</script>
