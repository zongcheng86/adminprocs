<template>
	<div class="sysSerial-container">
		<el-dialog v-model="state.showDialog" :width="800" draggable :close-on-click-modal="false">
			<template #header>
				<div style="color: #fff">
					<span>{{ state.title }}</span>
				</div>
			</template>
			<el-form :model="state.ruleForm" ref="ruleFormRef" label-width="auto" :rules="rules">
				<el-row :gutter="35">
					<el-col :xs="24" :sm="12" :md="12" :lg="12" :xl="12" class="mb20">
						<el-form-item label="序列号" prop="seq">
							<el-input-number v-model="state.ruleForm.seq" placeholder="请输入序列号" clearable :disabled="true" class="w100" />
						</el-form-item>
					</el-col>
					<el-col :xs="24" :sm="12" :md="12" :lg="12" :xl="12" class="mb20">
						<el-form-item label="使用分类" prop="type">
							<g-sys-dict v-model="state.ruleForm.type" :code="'SerialTypeEnum'" render-as="select" clearable :disabled="state.disabled" />
						</el-form-item>
					</el-col>
					<el-col :xs="24" :sm="12" :md="12" :lg="12" :xl="12" class="mb20">
						<el-form-item label="重置间隔" prop="resetInterval">
							<g-sys-dict v-model="state.ruleForm.resetInterval" :code="'ResetIntervalEnum'" render-as="select" clearable :disabled="state.disabled" />
						</el-form-item>
					</el-col>
					<el-col :xs="24" :sm="12" :md="12" :lg="12" :xl="12" class="mb20">
						<el-form-item label="表达式" prop="formater">
							<el-input v-model="state.ruleForm.formater" placeholder="表达式样例：R{yyyy}{MM}{dd}{HH}{mm}{ss}{SEQ}" clearable :disabled="state.disabled">
								<template #append>
                  <el-dropdown placement="bottom" @command="(val: any) => state.ruleForm.formater += val">
                    <el-button> 插槽 </el-button>
                    <template #dropdown>
                      <el-dropdown-menu>
                        <el-dropdown-item v-for="key in state.slotList" :key="key" :command="key">{{key}}</el-dropdown-item>
                      </el-dropdown-menu>
                    </template>
                  </el-dropdown>
								</template>
							</el-input>
						</el-form-item>
					</el-col>
					<el-col :xs="24" :sm="12" :md="12" :lg="12" :xl="12" class="mb20">
						<el-form-item label="最小值" prop="min">
							<el-input-number v-model="state.ruleForm.min" placeholder="请输入最小值" clearable :disabled="state.disabled" class="w100" />
						</el-form-item>
					</el-col>
					<el-col :xs="24" :sm="12" :md="12" :lg="12" :xl="12" class="mb20">
						<el-form-item label="排序" prop="orderNo">
							<el-input-number v-model="state.ruleForm.orderNo" placeholder="请输入排序" clearable :disabled="state.disabled" class="w100" />
						</el-form-item>
					</el-col>
					<el-col :xs="24" :sm="12" :md="12" :lg="12" :xl="12" class="mb20">
						<el-form-item label="最大值" prop="max">
							<el-input-number v-model="state.ruleForm.max" placeholder="请输入最大值" clearable :disabled="state.disabled" class="w100" />
						</el-form-item>
					</el-col>
					<el-col :xs="24" :sm="12" :md="12" :lg="12" :xl="12" class="mb20">
						<el-form-item label="备注" prop="remark">
							<el-input v-model="state.ruleForm.remark" placeholder="请输入备注" clearable :disabled="state.disabled" />
						</el-form-item>
					</el-col>
					<el-col :xs="24" :sm="24" :md="24" :lg="24" :xl="24" class="mb20" v-if="state.previewSeqNo">
            <el-form-item label="预览">
              {{ state.previewSeqNo }}
            </el-form-item>
          </el-col>
				</el-row>
			</el-form>
			<template #footer>
				<span class="dialog-footer">
					<el-button @click="() => (state.showDialog = false)">取 消</el-button>
					<el-button type="warning" icon="ele-View" @click="preview" v-reclick="500">预览</el-button>
					<el-button v-if="!state.disabled" @click="submit" type="primary" v-reclick="1000">确 定</el-button>
				</span>
			</template>
		</el-dialog>
	</div>
</template>
<script lang="ts" name="sysSerial" setup>
import { ref, reactive, onMounted } from 'vue';
import { ElMessage } from 'element-plus';
import type { FormRules } from 'element-plus';
import { getAPI } from '/@/utils/axios-utils';
import { SysSerialApi } from '/@/api-services/system/api';
import { UpdateSerialInput } from '/@/api-services/system/models';

//父级传递来的函数，用于回调
const emit = defineEmits(['handleQuery']);
const ruleFormRef = ref();
const state = reactive({
	title: '',
	loading: false,
	disabled: false,
	showDialog: false,
	previewSeqNo: '',
	slotList: [] as any[],
	ruleForm: {} as UpdateSerialInput,
});

// 自行添加其他规则
const rules = ref<FormRules>({
	type: [{ required: true, message: '请选择使用分类！', trigger: 'change' }],
	formater: [{ required: true, message: '请选择格式化！', trigger: 'blur' }],
  resetInterval: [{ required: true, message: '请选择重置方式！', trigger: 'blur' }],
	min: [{ required: true, message: '请输入最小值！', trigger: 'blur' }],
	orderNo: [{ required: true, message: '请输入排序！', trigger: 'blur' }],
	max: [{ required: true, message: '请输入最大值！', trigger: 'blur' }],
	status: [{ required: true, message: '请选择状态！', trigger: 'change' }],
});

// 页面加载时
onMounted(async () => {
	state.slotList = await getAPI(SysSerialApi).apiSysSerialSlotListGet().then(({data}) => data.result ?? []);
});

// 打开弹窗
const openDialog = async (row: any, title: string) => {
	state.title = title;
	state.disabled = title?.endsWith('详情');
	state.showDialog = true;
	ruleFormRef.value?.resetFields();
	row = JSON.parse(JSON.stringify(row ?? { status: 1, orderNo: 100 }));
	state.ruleForm = row.id ? await getAPI(SysSerialApi).apiSysSerialDetailGet(row.id).then((res) => res.data.result ?? row) : row;
	state.ruleForm.formater ??= '';
};

// 关闭弹窗
const closeDialog = () => {
	emit('handleQuery');
	state.showDialog = false;
};

// 预览
const preview = () => {
  getAPI(SysSerialApi).apiSysSerialPreviewPost(state.ruleForm).then(res => {
    if (res.data.result) {
      ElMessage.success("获取成功");
      state.previewSeqNo = res.data.result;
      state.ruleForm.seq ??= 0;
      state.ruleForm.seq += 1;
    } else {
      ElMessage.error("预览失败");
    }
  })
}

// 提交
const submit = async () => {
	ruleFormRef.value.validate(async (isValid: boolean, fields?: any) => {
		if (isValid) {
			let values = JSON.parse(JSON.stringify(state.ruleForm));
			// 处理多选字段值
			if (state.ruleForm.id) {
				await getAPI(SysSerialApi).apiSysSerialUpdatePost(values);
			} else {
				await getAPI(SysSerialApi).apiSysSerialAddPost(values);
			}
			closeDialog();
		} else {
			ElMessage({
				message: `表单有${Object.keys(fields).length}处验证失败，请修改后再提交`,
				type: 'error',
			});
		}
	});
};

//将属性或者函数暴露给父组件
defineExpose({ openDialog });
</script>
<style lang="scss" scoped></style>
