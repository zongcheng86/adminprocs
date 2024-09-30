<template>
	<el-row :gutter="10">
		<el-col :span="10">
			<div class="transfer-panel">
				<p class="transfer-panel__header">
					<el-checkbox v-model="state.leftAllChecked" :indeterminate="leftIndeterminate" :validate-event="false" @change="handleLeftAllChecked"> {{ props.leftTitle }} </el-checkbox>
					<span>{{ state.leftChecked.length }}/{{ props.leftData.length }}</span>
				</p>
				<div class="transfer-panel__body">
					<el-input class="transfer-panel__filter" v-model="state.leftKeyword" placeholder="搜索" :prefix-icon="Search" clearable :validate-event="false" />
					<el-checkbox-group v-show="true" v-model="state.leftChecked" :validate-event="false" class="transfer-panel__list">
						<el-checkbox
							v-for="(i, k) in leftFilterData"
							:key="k"
							:value="i[props.options.value]"
							:label="i[props.options.label]"
							:disabled="i[props.options.disabled]"
							:validate-event="false"
							class="transfer-panel__item"
						>
						</el-checkbox>
					</el-checkbox-group>
				</div>
			</div>
		</el-col>
		<el-col :span="4" class="transfer-buttons">
			<div class="transfer-buttons__item">
				<el-button type="primary" style="width: 100%" :icon="ArrowRight" @click="toRight">往右</el-button>
			</div>
			<div class="transfer-buttons__item">
				<el-button type="primary" style="width: 100%" :icon="ArrowLeft" @click="toLeft">往左</el-button>
			</div>
			<div class="transfer-buttons__item">
				<el-button type="primary" style="width: 100%" :icon="DArrowRight" @click="allToRight">全部往右</el-button>
			</div>
			<div class="transfer-buttons__item">
				<el-button type="primary" style="width: 100%" :icon="DArrowLeft" @click="allToLeft">全部往左</el-button>
			</div>
		</el-col>
		<el-col :span="10">
			<div class="transfer-panel">
				<p class="transfer-panel__header">
					<el-checkbox v-model="state.rightAllChecked" :indeterminate="rightIndeterminate" :validate-event="false" @change="handleRightAllChecked"> {{ props.rightTitle }} </el-checkbox>
					<span>{{ state.rightChecked.length }}/{{ props.rightData.length }}</span>
				</p>
				<div class="transfer-panel__body">
					<el-input class="transfer-panel__filter" v-model="state.rightKeyword" placeholder="搜索" :prefix-icon="Search" clearable :validate-event="false" />
					<el-checkbox-group v-show="true" v-model="state.rightChecked" :validate-event="false" class="transfer-panel__list">
						<el-checkbox
							v-for="(i, k) in rightFilterData"
							:key="k"
							:value="i[props.options.value]"
							:label="i[props.options.label]"
							:disabled="i[props.options.disabled]"
							:validate-event="false"
							class="transfer-panel__item"
						>
						</el-checkbox>
					</el-checkbox-group>
				</div>
			</div>
		</el-col>
	</el-row>
</template>

<script lang="ts" setup name="transfer">
import { watch, reactive, computed } from 'vue';

const props = defineProps({
	leftTitle: String,
	rightTitle: String,
	options: {
		type: Object,
		default: () => ({
			value: 'id',
			label: 'name',
			disabled: 'disabled',
		}),
	},
	leftData: { type: Array, default: () => [] }, //左边全部数据
	rightData: { type: Array, default: () => [] }, //右边全部数据
});

const emits = defineEmits(['left', 'right', 'allLeft', 'allRight', 'update:leftData', 'update:rightData']);

const state = reactive({
	leftAllChecked: false, //左边是否全选
	leftKeyword: '', //左边搜索关键词
	leftChecked: [], //左边选中数据
	rightAllChecked: false, //右边是否全选
	rightKeyword: '', //右边搜索关键词
	rightChecked: [], //右边选中数据
});

// 过滤左边数据
const leftFilterData = computed(() => {
	let result = props.leftData.filter((e) => e[props.options.label].toLowerCase().includes(state.leftKeyword.toLowerCase()));
	if (state.leftChecked.length > 0) {
		for (let i = state.leftChecked.length - 1; i >= 0; i--) {
			const index = result.findIndex((e) => e[props.options.value] == state.leftChecked[i]);
			// eslint-disable-next-line vue/no-side-effects-in-computed-properties
			if (index == -1) state.leftChecked.splice(i, 1);
		}
	}
	return result;
});

// 左边数据全选
const handleLeftAllChecked = (value: any) => {
	state.leftChecked = value ? leftFilterData.value.filter((e) => e[props.options.disabled] == false).map((e) => e[props.options.value]) : [];
};

// 左边数据半选状态
const leftIndeterminate = computed(() => {
	const checkedLength = state.leftChecked.length;
	const result = checkedLength > 0 && checkedLength < leftFilterData.value.filter((e) => e[props.options.disabled] == false).length;
	return result;
});

watch(
	() => state.leftChecked,
	(val: any[]) => {
		state.leftAllChecked = val.length > 0 && val.length == leftFilterData.value.filter((e) => e[props.options.disabled] == false).length;
	}
);

// 右边过滤数据
const rightFilterData = computed(() => {
	let result = props.rightData.filter((e) => e[props.options.label].toLowerCase().includes(state.rightKeyword.toLowerCase()));
	if (state.rightChecked.length > 0) {
		for (let i = state.rightChecked.length - 1; i >= 0; i--) {
			const index = result.findIndex((e) => e[props.options.value] == state.rightChecked[i]);
			// eslint-disable-next-line vue/no-side-effects-in-computed-properties
			if (index == -1) state.rightChecked.splice(i, 1);
		}
	}
	return result;
});

// 右边数据全选
const handleRightAllChecked = (value: any) => {
	state.rightChecked = value ? rightFilterData.value.filter((e) => e[props.options.disabled] == false).map((e) => e[props.options.value]) : [];
};

// 右边数据半选状态
const rightIndeterminate = computed(() => {
	const checkedLength = state.rightChecked.length;
	const result = checkedLength > 0 && checkedLength < rightFilterData.value.filter((e) => e[props.options.disabled] == false).length;
	return result;
});

watch(
	() => state.rightChecked,
	(val: any[]) => {
		state.rightAllChecked = val.length > 0 && val.length == rightFilterData.value.filter((e) => e[props.options.disabled] == false).length;
	}
);

// 左边中选中的变右边
const toRight = () => {
	if (state.leftChecked?.length > 0) {
		//取交集
		let adds = props.leftData.filter((e) => state.leftChecked.some((x) => x == e[props.options.value]));
		//取差集
		let cuts = props.leftData.filter((e) => state.leftChecked.every((x) => x != e[props.options.value]));
		emits('update:leftData', cuts);
		emits('update:rightData', props.rightData.concat(adds));
		emits('right');
		state.leftChecked = [];
	}
};

// 全部左边的变右边
const allToRight = () => {
	if (leftFilterData.value?.length > 0) {
		let temp = leftFilterData.value.filter((e) => e[props.options.disabled] == false);
		//取交集
		let adds = props.leftData.filter((e) => temp.some((x) => x[props.options.value] == e[props.options.value]));
		//取差集
		let cuts = props.leftData.filter((e) => temp.every((x) => x[props.options.value] != e[props.options.value]));
		emits('update:leftData', cuts);
		emits('update:rightData', props.rightData.concat(adds));
		emits('allRight');
		state.leftChecked = [];
	}
};

// 右边中选中的变左边
const toLeft = () => {
	if (state.rightChecked?.length > 0) {
		//取交集
		let adds = props.rightData.filter((e) => state.rightChecked.some((x) => x == e[props.options.value]));
		//取差集
		let cuts = props.rightData.filter((e) => state.rightChecked.every((x) => x != e[props.options.value]));
		emits('update:leftData', props.leftData.concat(adds));
		emits('update:rightData', cuts);
		emits('left');
		state.rightChecked = [];
	}
};

// 全部右边的变左边
const allToLeft = () => {
	if (rightFilterData.value?.length > 0) {
		let temp = rightFilterData.value.filter((e) => e[props.options.disabled] == false);
		//取交集
		let adds = props.rightData.filter((e) => temp.some((x) => x[props.options.value] == e[props.options.value]));
		//取差集
		let cuts = props.rightData.filter((e) => temp.every((x) => x[props.options.value] != e[props.options.value]));
		emits('update:leftData', props.leftData.concat(adds));
		emits('update:rightData', cuts);
		emits('allLeft');
		state.rightChecked = [];
	}
};
</script>

<style lang="scss" scoped>
.transfer-panel {
	overflow: hidden;
	display: inline-block;
	text-align: left;
	vertical-align: middle;
	width: 100%;
	max-height: 100%;
	box-sizing: border-box;
	position: relative;
	border: 1px solid #ebeef5;
	&__header {
		width: 100%;
		display: flex;
		align-items: center;
		justify-content: space-between;
		flex-wrap: nowrap;
		background: #f5f7fa;
		padding: 3px 6px;
		border-bottom: 1px solid #ebeef5;
	}
	&__body {
		height: 300px;
		.transfer-panel__filter {
			padding: 6px;
		}
		.transfer-panel__list {
			overflow: auto;
			height: calc(100% - 36px);
			.transfer-panel__item {
				display: block !important;
				padding-left: 6px;
			}
		}
	}
}
.transfer-buttons {
	display: flex;
	flex-direction: column;
	justify-content: center;
	align-items: center;
	&__item {
		padding-top: 10px;
		width: 100%;
	}
}
</style>
