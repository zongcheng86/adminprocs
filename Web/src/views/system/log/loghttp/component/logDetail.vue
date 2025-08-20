<template>
	<el-dialog v-model="state.visible" draggable overflow destroy-on-close>
		<template #header>
			<div style="color: #fff">
				<el-icon size="16" style="margin-right: 3px; display: inline; vertical-align: middle"> <ele-Document /> </el-icon>
				<span> 日志详情 </span>
			</div>
		</template>
		<el-scrollbar height="calc(100vh - 250px)">
			<el-form :model="data" label-width="auto">
				<el-tabs v-model="state.selectedTabName">
					<el-tab-pane label="请求信息">
						<el-form-item label="客户端">
							{{ data.httpClientName }}
						</el-form-item>
						<el-form-item label="接口描述">
							{{ data.httpApiDesc }}
						</el-form-item>
						<el-form-item label="请求地址">
							{{ data.requestUrl?.indexOf('?') == -1 ? data.requestUrl : data.requestUrl?.substring(0, data.requestUrl.indexOf('?')) }}
						</el-form-item>
            <el-form-item label="Query参数" v-if="data.requestUrl?.indexOf('?') != -1">
              <el-row v-for="(value, key, index) in queryObject">
                <el-col :span="4">
                  <el-input :value="key" readonly>
                </el-input>
                </el-col>
                <el-col :span="20">
                  <vue-json-pretty :data="tryJsonParse(value)" showLength showIcon showSelectController />
                </el-col>
              </el-row>
            </el-form-item>
						<el-form-item label="请求头">
							<vue-json-pretty :data="data.requestHeaders" showLength showIcon showLineNumber showSelectController />
						</el-form-item>
						<el-form-item label="请求体">
							<vue-json-pretty :data="data.requestBody" showLength showIcon showLineNumber showSelectController />
						</el-form-item>
					</el-tab-pane>
					<el-tab-pane label="响应信息">
						<el-form-item label="响应头">
							<vue-json-pretty :data="data.responseHeaders" showLength showIcon showLineNumber showSelectController />
						</el-form-item>
						<el-form-item label="响应体">
							<vue-json-pretty :data="data.responseBody" showLength showIcon showLineNumber showSelectController />
						</el-form-item>
					</el-tab-pane>
					<el-tab-pane label="异常信息" v-if="data.exception">
						<vue-json-pretty :data="data.exception" showLength showIcon showLineNumber showSelectController />
					</el-tab-pane>
				</el-tabs>
			</el-form>
		</el-scrollbar>
		<template #footer>
			<el-button @click="state.visible = false">关闭</el-button>
		</template>
	</el-dialog>
</template>
<script lang="ts" setup>
import {ref, reactive, computed} from 'vue';
import { StringToObj } from '/@/utils/json-utils';
import VueJsonPretty from 'vue-json-pretty';
import { LogHttp } from '/@/api-services/system';
const state = reactive({
	visible: false,
	selectedTabName: '0',
});
const data = ref<LogHttp>({});
const openDialog = (row: any) => {
	state.visible = true;
	data.value ??= {};
	state.selectedTabName = '0';
	data.value.requestUrl = StringToObj(row.requestUrl);
	data.value.requestHeaders = StringToObj(row.requestHeaders);
	data.value.requestBody = StringToObj(row.requestBody);
	data.value.responseHeaders = StringToObj(row.responseHeaders);
	data.value.responseBody = StringToObj(row.responseBody);
	data.value.exception = StringToObj(row.exception);
};

const queryObject = computed(() => Object.fromEntries(new URLSearchParams(new URL(data.value?.requestUrl ?? '').search)) ?? {});
const tryJsonParse = (str: string) => {
  try {
    return JSON.parse(str);
  } catch (e) {
    return str;
  }
};
defineExpose({
	openDialog,
});
</script>