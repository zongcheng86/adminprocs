// Admin.NET 项目的版权、商标、专利和其他相关权利均受相应法律法规的保护。使用本项目应遵守相关法律法规和许可证的要求。
//
// 本项目主要遵循 MIT 许可证和 Apache 许可证（版本 2.0）进行分发和使用。许可证位于源代码树根目录中的 LICENSE-MIT 和 LICENSE-APACHE 文件。
//
// 不得利用本项目从事危害国家安全、扰乱社会秩序、侵犯他人合法权益等法律法规禁止的活动！任何基于本项目二次开发而产生的一切法律纠纷和责任，我们不承担任何责任！

using Admin.NET.Core;

namespace Admin.NET.Core.SeedData;

/// <summary>
/// 代码生成模板配置表 表种子数据
/// </summary>
public class SysCodeGenTemplateSeedData : ISqlSugarEntitySeedData<SysCodeGenTemplate>
{
    /// <summary>
    /// 种子数据
    /// </summary>
    /// <returns></returns>
    public IEnumerable<SysCodeGenTemplate> HasData()
    {
        string recordList = @"
            [
			  {
			    ""Name"": ""web_api.ts.vm"",
			    ""Type"": 1,
			    ""SysFlag"": 1,
			    ""IsDefault"": true,
			    ""OutputFile"": ""api/{PagePath}/{TableNameLower}.ts"",
			    ""Describe"": ""(WEB)接口"",
			    ""OrderNo"": 100,
			    ""CreateTime"": ""1900-01-01 00:00:00"",
			    ""UpdateTime"": ""2025-01-13 23:02:29"",
			    ""CreateUserId"": null,
			    ""CreateUserName"": null,
			    ""UpdateUserId"": null,
			    ""UpdateUserName"": null,
			    ""IsDelete"": false,
			    ""Id"": 36036980201001
			  },
			  {
			    ""Name"": ""web_views_index.vue.vm"",
			    ""Type"": 1,
			    ""SysFlag"": 1,
			    ""IsDefault"": true,
			    ""OutputFile"": ""views/{PagePath}/{TableNameLower}/index.vue"",
			    ""Describe"": ""(WEB)列表页面"",
			    ""OrderNo"": 100,
			    ""CreateTime"": ""1900-01-01 00:00:00"",
			    ""UpdateTime"": ""2025-01-13 23:02:29"",
			    ""CreateUserId"": null,
			    ""CreateUserName"": null,
			    ""UpdateUserId"": null,
			    ""UpdateUserName"": null,
			    ""IsDelete"": false,
			    ""Id"": 36036980201002
			  },
			  {
			    ""Name"": ""web_views_editDialog.vue.vm"",
			    ""Type"": 1,
			    ""SysFlag"": 1,
			    ""IsDefault"": true,
			    ""OutputFile"": ""views/{PagePath}/{TableNameLower}/component/editDialog.vue"",
			    ""Describe"": ""(WEB)编辑对话框"",
			    ""OrderNo"": 100,
			    ""CreateTime"": ""1900-01-01 00:00:00"",
			    ""UpdateTime"": ""2025-01-13 23:02:29"",
			    ""CreateUserId"": null,
			    ""CreateUserName"": null,
			    ""UpdateUserId"": null,
			    ""UpdateUserName"": null,
			    ""IsDelete"": false,
			    ""Id"": 36036980201003
			  },
			  {
			    ""Name"": ""service_Service.cs.vm"",
			    ""Type"": 2,
			    ""SysFlag"": 1,
			    ""IsDefault"": true,
			    ""OutputFile"": ""Service/{TableName}/{TableName}Service.cs"",
			    ""Describe"": ""(服务端)业务"",
			    ""OrderNo"": 100,
			    ""CreateTime"": ""1900-01-01 00:00:00"",
			    ""UpdateTime"": ""2025-01-13 23:02:29"",
			    ""CreateUserId"": null,
			    ""CreateUserName"": null,
			    ""UpdateUserId"": null,
			    ""UpdateUserName"": null,
			    ""IsDelete"": false,
			    ""Id"": 36036980202001
			  },
			  {
			    ""Name"": ""service_InputDto.cs.vm"",
			    ""Type"": 2,
			    ""SysFlag"": 1,
			    ""IsDefault"": true,
			    ""OutputFile"": ""Service/{TableName}/Dto/{TableName}Input.cs"",
			    ""Describe"": ""(服务端)输入参数"",
			    ""OrderNo"": 100,
			    ""CreateTime"": ""1900-01-01 00:00:00"",
			    ""UpdateTime"": ""2025-01-13 23:02:29"",
			    ""CreateUserId"": null,
			    ""CreateUserName"": null,
			    ""UpdateUserId"": null,
			    ""UpdateUserName"": null,
			    ""IsDelete"": false,
			    ""Id"": 36036980202002
			  },
			  {
			    ""Name"": ""service_OutputDto.cs.vm"",
			    ""Type"": 2,
			    ""SysFlag"": 1,
			    ""IsDefault"": true,
			    ""OutputFile"": ""Service/{TableName}/Dto/{TableName}Output.cs"",
			    ""Describe"": ""(服务端)输出参数"",
			    ""OrderNo"": 100,
			    ""CreateTime"": ""1900-01-01 00:00:00"",
			    ""UpdateTime"": ""2025-01-13 23:02:29"",
			    ""CreateUserId"": null,
			    ""CreateUserName"": null,
			    ""UpdateUserId"": null,
			    ""UpdateUserName"": null,
			    ""IsDelete"": false,
			    ""Id"": 36036980202003
			  },
			  {
			    ""Name"": ""sys_menu_seed_data.cs.vm"",
			    ""Type"": 3,
			    ""SysFlag"": 1,
			    ""IsDefault"": true,
			    ""OutputFile"": ""SeedData/{TableName}MenuSeedData.cs"",
			    ""Describe"": ""(服务端)业务菜单种子数据"",
			    ""OrderNo"": 100,
			    ""CreateTime"": ""1900-01-01 00:00:00"",
			    ""UpdateTime"": ""2025-01-13 23:02:29"",
			    ""CreateUserId"": null,
			    ""CreateUserName"": null,
			    ""UpdateUserId"": null,
			    ""UpdateUserName"": null,
			    ""IsDelete"": false,
			    ""Id"": 36036980202004
			  },
			  {
			    ""Name"": ""web_views_el_table_index.vue.vm"",
			    ""Type"": 1,
			    ""SysFlag"": 1,
			    ""IsDefault"": false,
			    ""OutputFile"": ""views/{PagePath}/{TableNameLower}/index.vue"",
			    ""Describe"": ""(WEB)列表页面,基于el-table"",
			    ""OrderNo"": 100,
			    ""CreateTime"": ""1900-01-01 00:00:00"",
			    ""UpdateTime"": ""2025-01-13 23:02:29"",
			    ""CreateUserId"": null,
			    ""CreateUserName"": null,
			    ""UpdateUserId"": null,
			    ""UpdateUserName"": null,
			    ""IsDelete"": false,
			    ""Id"": 36036980203001
			  },
			  {
			    ""Name"": ""PartialService_Service.cs.vm"",
			    ""Type"": 2,
			    ""SysFlag"": 1,
			    ""IsDefault"": true,
			    ""OutputFile"": ""PartialService/{TableName}/{TableName}Service.cs"",
			    ""Describe"": ""(服务端)Partial业务"",
			    ""OrderNo"": 100,
			    ""CreateTime"": ""1900-01-01 00:00:00"",
			    ""UpdateTime"": ""2025-01-13 21:25:43"",
			    ""CreateUserId"": null,
			    ""CreateUserName"": null,
			    ""UpdateUserId"": null,
			    ""UpdateUserName"": null,
			    ""IsDelete"": false,
			    ""Id"": 36036980203002
			  },
			  {
			    ""Name"": ""web_views_Tree.vue.vm"",
			    ""Type"": 1,
			    ""SysFlag"": 1,
			    ""IsDefault"": true,
			    ""OutputFile"": ""views/{PagePath}/{TableNameLower}/component/{TableNameLower}Tree.vue"",
			    ""Describe"": ""(WEB)左树控件"",
			    ""OrderNo"": 100,
			    ""CreateTime"": ""1900-01-01 00:00:00"",
			    ""UpdateTime"": ""2025-01-13 21:25:43"",
			    ""CreateUserId"": null,
			    ""CreateUserName"": null,
			    ""UpdateUserId"": null,
			    ""UpdateUserName"": null,
			    ""IsDelete"": false,
			    ""Id"": 36036980203004
			  },
			  {
			    ""Name"": ""PartialEntity_Entity.cs.vm"",
			    ""Type"": 2,
			    ""SysFlag"": 1,
			    ""IsDefault"": true,
			    ""OutputFile"": ""PartialEntity/{TableName}Entity.cs"",
			    ""Describe"": ""(实体)Partial"",
			    ""OrderNo"": 100,
			    ""CreateTime"": ""1900-01-01 00:00:00"",
			    ""UpdateTime"": ""2025-01-13 21:25:43"",
			    ""CreateUserId"": null,
			    ""CreateUserName"": null,
			    ""UpdateUserId"": null,
			    ""UpdateUserName"": null,
			    ""IsDelete"": false,
			    ""Id"": 36036980203005
			  },
			  {
			    ""Name"": ""web_views_List.vue.vm"",
			    ""Type"": 1,
			    ""SysFlag"": 1,
			    ""IsDefault"": true,
			    ""OutputFile"": ""views/{PagePath}/{TableNameLower}/component/{TableNameLower}List.vue"",
			    ""Describe"": ""(WEB)列表控件"",
			    ""OrderNo"": 100,
			    ""CreateTime"": ""1900-01-01 00:00:00"",
			    ""UpdateTime"": ""2025-01-13 21:25:43"",
			    ""CreateUserId"": null,
			    ""CreateUserName"": null,
			    ""UpdateUserId"": null,
			    ""UpdateUserName"": null,
			    ""IsDelete"": false,
			    ""Id"": 36036980203006
			  }
			]
        ";
        List<SysCodeGenTemplate> records = Newtonsoft.Json.JsonConvert.DeserializeObject<List<SysCodeGenTemplate>>(recordList);

        // 后处理数据的特殊字段
        //for (int i = 0; i < records.Count; i++) { }

        return records;
    }
}