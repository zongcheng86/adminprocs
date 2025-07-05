<template>
	<div class="group-panel" v-loading="state.isLoading">
		<el-button-group class="group-panel-buttonGroup">
			<el-button icon="ele-CirclePlus" size="small" @click="createFormShow">{{ $t('新增分组') }}</el-button>
			<el-dropdown split-button @command="handleCommand" size="small" :icon="Delete" @click="editFormShow">
				{{ $t('编辑分组') }}
				<template v-slot:dropdown>
					<el-dropdown-menu>
						<el-dropdown-item command="del" :icon="Delete">{{ $t('删除分组') }}</el-dropdown-item>
						<el-dropdown-item command="refresh" :icon="RefreshRight">{{ $t('刷新分组') }}</el-dropdown-item>
					</el-dropdown-menu>
				</template>
			</el-dropdown>
		</el-button-group>
		<el-card :loading="true" class="group-panel-tree" shadow="never">
			<el-scrollbar>
				<div v-if="state.groupTree">
					<el-tree
						ref="groupTree"
						:data="state.groupTree"
						:props="state.defaultProps"
						:default-expand-all="true"
						:expand-on-click-node="false"
						:highlight-current="true"
						@node-click="(group: SysReportGroup) => emit('nodeClick', group)"
					/>
				</div>
				<div v-else>
					<el-empty />
				</div>
			</el-scrollbar>
		</el-card>

		<EditReportGroup ref="editReportGroup" :title="state.title" @handleQuery="handleQuery"></EditReportGroup>
	</div>
</template>

<script setup lang="ts" name="sysReportGroup">
import { onMounted, reactive, ref } from 'vue';
import { ElMessage, ElMessageBox, ElTree } from 'element-plus';
import { Delete, RefreshRight } from '@element-plus/icons-vue';
import { useI18n } from 'vue-i18n';

import EditReportGroup from './editReportGroup.vue';

import { getAPI } from '/@/utils/axios-utils';
import { SysReportGroup, SysReportGroupApi } from '/@/api-services';

const { t } = useI18n();

// 定义子组件向父组件传值/事件
const emit = defineEmits(['nodeClick']);

const groupTree = ref<InstanceType<typeof ElTree>>();
const editReportGroup = ref<InstanceType<typeof EditReportGroup>>();

const state = reactive({
	/** 是否加载中 */
	isLoading: false,
	title: '',
	groupTree: [],
	defaultProps: {
		children: 'children',
		label: 'label',
	},
});

onMounted(() => {
	getGroupTree();
});

const getGroupTree = () => {
	state.isLoading = true;
	getAPI(SysReportGroupApi)
		.apiSysReportGroupListGet()
		.then((res) => {
			getTree(res.data.result ?? []);
			let rootGroup = [{ id: 0, label: t('全部'), value: 0, children: [] }];
			rootGroup[0].children = res.data.result as [];
			state.groupTree = rootGroup as [];
		})
		.finally(() => {
			state.isLoading = false;
		});
};

const getTree = (tree: SysReportGroup[]): [] => {
	tree.forEach((r: any) => {
		r.label = `${r.number}[${r.name}]`;
		r.value = r.id;
	});
	return [];
};

const handleCommand = (cmd: string) => {
	switch (cmd) {
		//刷新
		case 'refresh':
			getGroupTree();
			break;
		//删除分组
		case 'del':
			const currData = groupTree.value!.getCurrentNode();
			if (currData) {
				reportGroupDelete(currData.id, currData.label);
			}
			break;
	}
};

const createFormShow = () => {
	state.title = t('新增分组');
	editReportGroup.value?.openDialog({});
};

const editFormShow = () => {
	const currData = groupTree.value!.getCurrentNode();
	if (!currData) {
		ElMessage.error(t('请选择分组后编辑'));
		return;
	}
	if (currData.id == 0) {
		ElMessage.error(t('请选择有效的分组节点'));
		return;
	}
	state.title = t('编辑分组');
	editReportGroup.value?.openDialog(currData);
};

const reportGroupDelete = (recordId: number, label: string) => {
	if (recordId == 0) {
		ElMessage.error(t('请选择有效的分组节点'));
		return;
	}

	ElMessageBox.confirm(t('确认删除？', { label: label }), t('提示'), {
		confirmButtonText: t('确定'),
		cancelButtonText: t('取消'),
		type: 'warning',
	}).then(() => {
		getAPI(SysReportGroupApi)
			.apiSysReportGroupDeletePost({ id: recordId })
			.then((res) => {
				ElMessage.success(t('删除成功'));
				getGroupTree();
			});
	});
};

const handleQuery = () => {
	getGroupTree();
};
</script>

<style scoped lang="scss">
.group-panel {
	background-color: var(--el-fill-color-blank);
	display: flex;
	flex-direction: column;
	height: 100%;

	.group-panel-buttonGroup {
		width: 100%;
		padding: 5px 0 10px 0;
	}

	.group-panel-tree {
		flex: 1;

		:deep(.el-card__body) {
			padding: 0px;
			height: 100%;
		}
	}
}
</style>
