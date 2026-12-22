# 中文技能合集

按使用场景查找技能。每项技能有独立目录，可以单独安装，也可以直接查看示例。

## 页面交互

### [页面液态高亮块与仪表盘交互](页面交互/liquid-dashboard-interactions/SKILL.md)

为管理后台、经营看板和业务工作台设计交互。可以只改一处导航，也可以把几个效果组合成可操作的离线原型。已有项目优先沿用原来的品牌、组件、权限与数据口径。

| 编号 | 交互 | 用在什么地方 |
| --- | --- | --- |
| 01 | 液态高亮块 | 切换菜单时，玻璃胶囊沿移动方向拉伸，滑到新位置后回弹 |
| 02 | 卡片追光 | 柔光与局部亮边跟随指针，卡片轻微倾斜，移出后复位 |
| 03 | 模块原位放大 | 从原卡片展开详情，通过底部缩略条切换模块，再回到网格 |
| 04 | 水滴分裂筛选 | 展开时间选项，选定后合拢，指标和图表同步过渡 |
| 05 | 命令面板 | 用搜索按钮、Ctrl+K 或 ⌘K 查找入口，方向键选择，回车跳转 |
| 06 | 玻璃停靠栏 | 把菜单移到底部，图标按指针距离放大，保留当前页标记 |

[设计提示词](页面交互/liquid-dashboard-interactions/references/video-prompts.md) · [实现与验收指南](页面交互/liquid-dashboard-interactions/references/interaction-guide.md) · [离线示例源码](页面交互/liquid-dashboard-interactions/assets/dashboard.html)

## 先看效果

在仓库首页选择 **Code → Download ZIP**。解压后用浏览器打开 `页面交互/liquid-dashboard-interactions/assets/dashboard.html`。示例使用模拟数据，无需服务器。

先切换左侧渠道，再把鼠标移到指标卡上。点开销售走势，用底部缩略卡换到另一项，按 Esc 收回。右上角可以切换统计周期、搜索渠道或切换为停靠栏。

## 在本机使用

将解压后的整个 `liquid-dashboard-interactions` 文件夹放入本机的 Codex 技能目录，保留里面的 `agents`、`assets`、`references` 和 `SKILL.md`。默认位置为 `~/.codex/skills/`，自定义环境使用对应的技能目录。若已有同名目录，先核对版本与本地改动。

打开新会话，使用中文名称「页面液态高亮块与仪表盘交互」或调用标识 `$liquid-dashboard-interactions`。原口令 `页面液态高亮块dashboard交互skill` 也列在技能说明中。

**只改一处**

> 使用页面液态高亮块与仪表盘交互，只给左侧菜单加 01。保留原有路由、权限、字号和配色。

**制作交互原型**

> 使用 $liquid-dashboard-interactions，为订单工作台做 03 和 04 的离线原型。用模拟数据，保留筛选状态，不接入实际订单系统。
