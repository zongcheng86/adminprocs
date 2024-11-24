<template>
	<div class="sys-grantTable-container">
		<el-drawer v-model="state.isVisible" size="55%">
			<template #header>
				<div style="color: #fff">
					<el-icon size="16" style="margin-right: 3px; display: inline; vertical-align: middle"> <ele-Menu /> </el-icon>
					<span>{{ state.drawerTitle }}</span>
				</div>
			</template>
			<div>
				<NoticeBar leftIcon="iconfont icon-tongzhi2" text="非超管角色禁止授权系统核心模块表格资源！！！" :scrollable="true" style="margin: 5px" />
			</div>
			<div v-loading="state.loading">
				<el-tree
					ref="treeRef"
					:data="state.roleTableData"
					node-key="id"
					show-checkbox
					:props="{ children: 'columns', label: 'label', class: 'penultimate-node' }"
					icon="ele-Grid"
					highlight-current
					default-expand-all
					style="margin: 10px"
				/>
			</div>
			<template #footer>
				<div style="margin-bottom: 20px; margin-right: 20px">
					<el-button @click="cancel">取 消</el-button>
					<el-button type="primary" @click="submit">确 定</el-button>
				</div>
			</template>
		</el-drawer>
	</div>
</template>

<script lang="ts" setup>
import { reactive, onMounted, ref } from 'vue';
import type { ElTree } from 'element-plus';
import NoticeBar from '/@/components/noticeBar/index.vue';

import { getAPI } from '/@/utils/axios-utils';
import { SysRoleApi } from '/@/api-services/api';
import { RoleTableOutput, UpdateRoleInput } from '/@/api-services/models';

const ruleFormRef = ref();
const treeRef = ref<InstanceType<typeof ElTree>>();
const state = reactive({
	loading: false,
	isVisible: false,
	drawerTitle: '',
	menuIdList: [] as any,
	roleId: 0,
	ruleForm: {} as UpdateRoleInput,
	roleTableData: [] as Array<RoleTableOutput>, // 表格字段数据
});

// 页面初始化
onMounted(async () => {
	state.loading = true;
	var res = await getAPI(SysRoleApi).apiSysRoleAllTableColumnListGet();
	state.roleTableData = res.data.result ?? [];
	state.loading = false;
});

// 打开页面
const openDrawer = async (row: any) => {
	state.roleId = row.id;
	state.drawerTitle = '设置角色字段黑名单【' + row.name + '】';

	state.loading = true;
	ruleFormRef.value?.resetFields();
	treeRef.value?.setCheckedKeys([]); // 清空选中值
	state.ruleForm = JSON.parse(JSON.stringify(row));
	if (row.id != undefined) {
		var res = await getAPI(SysRoleApi).apiSysRoleRoleTableRoleIdGet(row.id);
		setTimeout(() => {
			treeRef.value?.setCheckedKeys(res.data.result ?? []);
		}, 100);
	}
	state.loading = false;
	state.isVisible = true;
};

// 取消
const cancel = () => {
	state.isVisible = false;
};

// 提交
const submit = async () => {
	state.menuIdList = treeRef.value?.getCheckedKeys() as Array<number>; //.concat(treeRef.value?.getHalfCheckedKeys());
	await getAPI(SysRoleApi).apiSysRoleGrantRoleTablePost({ id: state.roleId, tableColumnList: state.menuIdList });
	cancel();
};

// 导出对象
defineExpose({ openDrawer });
</script>

<style lang="scss" scoped>
:deep(.penultimate-node) {
	.el-tree-node__children {
		padding-left: 35px;
		white-space: pre-wrap;
		line-height: 100%;

		.el-tree-node {
			display: inline-block;
		}

		.el-tree-node__content {
			padding-left: 5px !important;
			padding-right: 5px;

			// .el-tree-node__expand-icon {
			// 	display: none;
			// }
		}
	}
}
</style>
