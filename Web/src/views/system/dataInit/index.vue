<template>	
	<div class="prj-entry-container full-height">
		<el-row :gutter="8" style="width: 100%; height: 100%; flex: 1">
			<el-col :span="12" :xs="24" class="full-height">
				<EntityList ref="EntityListRef"/>
			</el-col>		
			<el-col :span="12" :xs="24" class="full-height">
				<SeedDataList ref="SeedDataListRef"/>
			</el-col>	
		</el-row>
	</div>
</template>

<script lang="ts" setup name="baseInfo">
import { onMounted, reactive, ref } from 'vue';
import { ElMessageBox, ElMessage } from "element-plus";
import EntityList from '/@/views/system/dataInit/component/entityList.vue';
import SeedDataList from '/@/views/system/dataInit/component/seedDataList.vue';
const EntityListRef = ref<InstanceType<typeof EntityList>>();
const SeedDataListRef = ref<InstanceType<typeof SeedDataList>>();
// 变量
const state = reactive({
	queryParams: {
		searchKey: undefined,
		projectName: undefined,
		financingProjectName: undefined,
		projectType: undefined,
		constructionStatus: undefined,
		approvalNumber: undefined,
		approvalDate: undefined,
		constructionAddress: undefined,
	}
});

// 页面初始化
onMounted(() => {
	EntityListRef.value?.listhandleQuery(state.queryParams);//列表控件初始化不请求数据，这里要请求一下
});
</script>

<style lang="scss" scoped>
.prj-entry-container {
  height: 100%;
  display: flex;
  flex-direction: column;
}

.full-height {
  display: flex;
  flex-direction: column;
  height: 100%;
}

:deep(.el-input),
:deep(.el-select),
:deep(.el-input-number) {
	width: 100%;
}
:deep(.el-slider .el-input-number){
	width: auto;
}
</style>
