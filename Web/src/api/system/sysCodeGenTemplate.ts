import request from '/@/utils/request';
enum Api {
  ListSysCodeGenTemplate = '/api/sysCodeGenTemplate/list',
}

// 获取代码生成模板配置列表
export const listSysCodeGenTemplate = (params?: any) =>
	request({
		url: Api.ListSysCodeGenTemplate,
		method: 'get',
		data: params,
	});


