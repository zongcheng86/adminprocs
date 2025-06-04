import request from '/@/utils/request';
enum Api {
	EntityClassList = '/api/sysDataInit/classList',
	SeedDataList = '/api/sysDataInit/seedDataList',
    InitTable = '/api/sysDataInit/initTable',
    InitSeedData = '/api/sysDataInit/initSeedData',
}

// 获取所有实体类
export const getEntityClassList = (params?: any) =>
	request({
		url: `${Api.EntityClassList}/${params}`,
		method: 'get',
	});

// 获取所有种子数据
export const getSeedDataList = (params?: any) =>
	request({
		url: `${Api.SeedDataList}/${params}`,
		method: 'get',
	});

// 初始化表
export const initTable = (params?: any) =>
	request({
		url: `${Api.InitTable}`,
		method: 'post',
        data: params,
	});

// 初始化种子数据
export const initSeedData = (params?: any) =>
	request({
		url: `${Api.InitSeedData}`,
		method: 'post',
        data: params,
	});
