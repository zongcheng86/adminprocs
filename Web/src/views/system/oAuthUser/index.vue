<template>
	<div class="sysOAuthUser-container">
		<el-card shadow="hover" :body-style="{ paddingBottom: '0' }">
			<el-form :model="state.queryParams" ref="queryForm" :inline="true">
				<el-form-item label="账号">
					<el-input v-model="state.queryParams.account" placeholder="账号" clearable />
				</el-form-item>
				<el-form-item label="昵称">
					<el-input v-model="state.queryParams.nickName" placeholder="昵称" clearable />
				</el-form-item>
				<el-form-item label="手机号码">
					<el-input v-model="state.queryParams.mobile" placeholder="手机号码" clearable />
				</el-form-item>
				<el-form-item>
					<el-button-group>
						<el-button type="primary" icon="ele-Search" @click="handleQuery" v-auth="'sysOAuthUser:page'"> 查询 </el-button>
						<el-button icon="ele-Refresh" @click="resetQuery"> 重置 </el-button>
					</el-button-group>
				</el-form-item>
			</el-form>
		</el-card>

		<el-card class="full-table" shadow="hover" style="margin-top: 5px">
			<el-table :data="state.oAuthUserData" style="width: 100%" v-loading="state.loading" border>
				<el-table-column type="index" label="序号" width="55" align="center" />
				<el-table-column prop="platformType" label="平台类型" min-width="80" align="center" show-overflow-tooltip>
					<template #default="scope">
						<el-tag v-if="scope.row.platformType === 1"> 微信公众号 </el-tag>
						<el-tag v-else-if="scope.row.platformType === 2"> 微信小程序 </el-tag>
						<el-tag v-else-if="scope.row.platformType === 3"> QQ </el-tag>
						<el-tag v-else-if="scope.row.platformType === 4"> Gitee </el-tag>
						<el-tag v-else-if="scope.row.platformType === 5"> Alipay </el-tag>
						<el-tag v-else> 未知 </el-tag>
					</template>
				</el-table-column>
				<el-table-column prop="account" label="账号" min-width="150" align="center" show-overflow-tooltip>
					<template #default="scope">
						<a :href="scope.row.platformType === 4 ? 'https://gitee.com/' + scope.row.account : ''" target="_blank">
							{{ scope.row.account }}
						</a>
					</template>
				</el-table-column>
				<el-table-column prop="nickName" label="昵称" min-width="150" align="center" show-overflow-tooltip />
				<el-table-column prop="avatar" label="头像" min-width="100" align="center">
					<template #default="scope">
						<el-avatar :src="scope.row.avatar.indexOf('no_portrait.png') > 0 ? '' : scope.row.avatar" :size="32" :style="'vertical-align: middle; color: white; background-color: ' + getRandomColor()">
							{{ scope.row.nickName?.slice(0, 1).toUpperCase() }}
						</el-avatar>
					</template>
				</el-table-column>
				<el-table-column prop="email" label="邮箱" min-width="150" align="center" show-overflow-tooltip />
				<!-- <el-table-column prop="mobile" label="手机号码" min-width="120" align="center" show-overflow-tooltip /> -->
				<!-- <el-table-column prop="sex" label="性别" width="100" align="center" show-overflow-tooltip>
					<template #default="scope">
						<el-tag v-if="scope.row.sex == 1"> 男 </el-tag>
						<el-tag type="danger" v-else> 女 </el-tag>
					</template>
				</el-table-column> -->
				<el-table-column prop="ipAddress" label="IP地址" min-width="150" align="center" show-overflow-tooltip />
				<el-table-column label="地址" min-width="200" align="center" show-overflow-tooltip>
					<template #default="scope"> {{ scope.row.country }}{{ scope.row.province }}{{ scope.row.city }} </template>
				</el-table-column>
				<!-- <el-table-column label="介绍" min-width="250" align="center" show-overflow-tooltip>
					<template #default="scope"> {{ scope.row.remark.split(';').length == 7 ? scope.row.remark.split(';')[5] : '' }} </template>
				</el-table-column> -->
				<!-- <el-table-column prop="remark" label="备注" align="center" show-overflow-tooltip>
					<template #default="scope"> {{ scope.row.remark.split(';').length == 7 ? scope.row.remark.split(';')[5] : '' }} </template>
				</el-table-column> -->
				<!-- <el-table-column prop="openId" label="OpenId" align="center" show-overflow-tooltip /> -->
				<!-- <el-table-column prop="unionId" label="UnionId" align="center" show-overflow-tooltip /> -->
				<el-table-column prop="remark" label="备注" min-width="250" align="center" show-overflow-tooltip>
					<template #default="scope">
						<div v-if="scope.row.remark.split(';').length == 7">
							<el-tag effect="light"> 关注 {{ scope.row.remark.split(';')[3] }} </el-tag>
							<el-tag type="warning" effect="light" style="margin-left: 5px" v-if="scope.row.remark.split(';')[1] > 0"> 粉丝 {{ scope.row.remark.split(';')[1] }} </el-tag>
							<el-tag type="info" effect="light" style="margin-left: 5px"> {{ formatDate(new Date(scope.row.remark.split(';')[6]), 'YYYY-mm-dd HH:MM:SS') }} </el-tag>
						</div>
					</template>
				</el-table-column>
				<!-- <el-table-column prop="updateTime" label="更新时间" min-width="150" align="center" show-overflow-tooltip /> -->
				<el-table-column prop="createTime" label="创建时间" min-width="150" align="center" show-overflow-tooltip />
				<el-table-column label="修改记录" width="100" align="center" show-overflow-tooltip>
					<template #default="scope">
						<ModifyRecord :data="scope.row" />
					</template>
				</el-table-column>
				<!-- <el-table-column label="操作" width="140" fixed="right" align="center" show-overflow-tooltip>
					<template #default="scope">
						<el-button icon="ele-Edit" size="small" text type="primary" @click="openEditOAuthUser(scope.row)" v-auth="'sysOAuthUser:update'"> 编辑 </el-button>
						<el-button icon="ele-Delete" size="small" text type="danger" @click="delOAuthUser(scope.row)" v-auth="'sysOAuthUser:delete'"> 删除 </el-button>
					</template>
				</el-table-column> -->
			</el-table>
			<el-pagination
				v-model:currentPage="state.tableParams.page"
				v-model:page-size="state.tableParams.pageSize"
				:total="state.tableParams.total"
				:page-sizes="[10, 20, 50, 100]"
				small
				background
				@size-change="handleSizeChange"
				@current-change="handleCurrentChange"
				layout="total, sizes, prev, pager, next, jumper"
			/>
		</el-card>

		<EditOAuthUser ref="editOAuthUserRef" :title="state.editOAuthUserTitle" @handleQuery="handleQuery" />
	</div>
</template>

<script lang="ts" setup name="sysOAuthUser">
import { onMounted, reactive, ref } from 'vue';
import { ElMessageBox, ElMessage } from 'element-plus';
import { formatDate } from '/@/utils/formatTime';
import EditOAuthUser from '/@/views/system/oAuthUser/component/editOAuthUser.vue';
import ModifyRecord from '/@/components/table/modifyRecord.vue';

import { getAPI } from '/@/utils/axios-utils';
import { SysOAuthUserApi } from '/@/api-services/api';
import { SysOAuthUser } from '/@/api-services/models';

const editOAuthUserRef = ref<InstanceType<typeof EditOAuthUser>>();
const state = reactive({
	loading: false,
	oAuthUserData: [] as Array<SysOAuthUser>,
	queryParams: {
		account: undefined,
		nickName: undefined,
		mobile: undefined,
	},
	tableParams: {
		page: 1,
		pageSize: 20,
		total: 0 as any,
	},
	editOAuthUserTitle: '',
});

onMounted(async () => {
	handleQuery();
});

// 查询操作
const handleQuery = async () => {
	state.loading = true;
	let params = Object.assign(state.queryParams, state.tableParams);
	var res = await getAPI(SysOAuthUserApi).apiSysOAuthUserPagePost(params);
	state.oAuthUserData = res.data.result?.items ?? [];
	state.tableParams.total = res.data.result?.total;
	state.loading = false;
};

// 重置操作
const resetQuery = () => {
	state.queryParams.account = undefined;
	state.queryParams.nickName = undefined;
	state.queryParams.mobile = undefined;
	handleQuery();
};

// 打开编辑页面
const openEditOAuthUser = (row: any) => {
	state.editOAuthUserTitle = '编辑OAuth账号';
	editOAuthUserRef.value?.openDialog(row);
};

// 删除
const delOAuthUser = (row: any) => {
	ElMessageBox.confirm(`确定删除OAuth账号：【${row.account}】?`, '提示', {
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

// 改变页面容量
const handleSizeChange = (val: number) => {
	state.tableParams.pageSize = val;
	handleQuery();
};

// 改变页码序号
const handleCurrentChange = (val: number) => {
	state.tableParams.page = val;
	handleQuery();
};

// 获取随机颜色
const getRandomColor = () => {
	var r = Math.round(Math.random() * 255),
		g = Math.round(Math.random() * 255),
		b = Math.round(Math.random() * 255);
	var color = (r << 16) | (g << 8) | b;
	return '#' + color.toString(16);
};
</script>
