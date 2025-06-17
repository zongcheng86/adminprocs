import { createApp } from 'vue';
import pinia from '/@/stores/index';
import App from '/@/App.vue';
import router from '/@/router';
import { directive } from '/@/directive/index';
import { i18n } from '/@/i18n/index';
import other from '/@/utils/other';
import ElementPlus from 'element-plus';
import '/@/theme/index.scss';
// 动画库
import 'animate.css';
// 栅格布局
import VueGridLayout from 'vue-grid-layout';
// 电子签名
import VueSignaturePad from 'vue-signature-pad';
// 组织架构图
import vue3TreeOrg from 'vue3-tree-org';
import 'vue3-tree-org/lib/vue3-tree-org.css';
// VForm3 表单设计
import VForm3 from 'vform3-builds';
import 'vform3-builds/dist/designer.style.css';
// Vxe-Table
import { setupVXETable } from '/@/hooks/setupVXETableHook';
// IM聊天框
import JwChat from 'jwchat';
import 'jwchat/lib/style.css';
// 自定义字典组件
import sysDict from '/@/components/sysDict/sysDict.vue';
import ElementPlusX from 'vue-element-plus-x';
import 'vue-markdown-shiki/style'
import markdownPlugin from 'vue-markdown-shiki'    //markodwn渲染组件,由于element-plus-x的thinking不支持markdown，所以需要单独引入,未来element-plus-x组成成熟应该会被移转
// 关闭自动打印
import { disAutoConnect } from 'vue-plugin-hiprint';


disAutoConnect();

const app = createApp(App);
directive(app);
other.elSvg(app);

// 注册全局字典组件
app.component('GSysDict', sysDict);

app.use(pinia).use(i18n).use(router).use(ElementPlus).use(setupVXETable).use(VueGridLayout).use(VForm3).use(VueSignaturePad).use(vue3TreeOrg).use(JwChat).use(ElementPlusX).use(markdownPlugin).mount('#app');
