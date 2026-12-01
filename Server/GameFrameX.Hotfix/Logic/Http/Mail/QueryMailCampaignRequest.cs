// ==========================================================================================
//   GameFrameX 组织及其衍生项目的版权、商标、专利及其他相关权利
//   GameFrameX organization and its derivative projects' copyrights, trademarks, patents, and related rights
//   均受中华人民共和国及相关国际法律法规保护。
//   are protected by the laws of the People's Republic of China and related international regulations.
//   使用本项目须严格遵守相应法律法规及开源许可证之规定。
//   Usage of this project must strictly comply with applicable laws, regulations, and open-source licenses.
//   本项目采用 Apache License 2.0 单协议分发，
//   This project is licensed solely under the Apache License 2.0,
//   完整许可证文本请参见源代码根目录下的 LICENSE 文件。
//   please refer to the LICENSE file in the root directory of the source code for the full license text.
//   禁止利用本项目实施任何危害国家安全、破坏社会秩序、
//   It is prohibited to use this project to engage in any activities that endanger national security, disrupt social order,
//   侵犯他人合法权益等法律法规所禁止的行为！
//   or infringe upon the legitimate rights and interests of others, as prohibited by laws and regulations!
//   因基于本项目二次开发所产生的一切法律纠纷与责任，
//   Any legal disputes and liabilities arising from secondary development based on this project
//   本项目组织与贡献者概不承担。
//   shall be borne solely by the developer; the project organization and contributors assume no responsibility.
//   GitHub 仓库：https://github.com/GameFrameX
//   GitHub Repository: https://github.com/GameFrameX
//   Gitee  仓库：https://gitee.com/GameFrameX
//   Gitee Repository:  https://gitee.com/GameFrameX
//   CNB  仓库：https://cnb.cool/GameFrameX
//   CNB Repository:  https://cnb.cool/GameFrameX
//   官方文档：https://gameframex.doc.alianblank.com/
//   Official Documentation: https://gameframex.doc.alianblank.com/
//  ==========================================================================================


using System.Collections.Generic;
using GameFrameX.Apps.Player.Mail;
using GameFrameX.Apps.Player.Mail.Entity;
using GameFrameX.Hotfix.Logic.Player.Mail;

namespace GameFrameX.Hotfix.Logic.Http.Mail
{
    /// <summary>
    /// 查询 Campaign 请求体。所有过滤条件为 AND 关系，空 / 0 表示不限。
    /// </summary>
public sealed class QueryMailCampaignRequest : IHttpMessageRequest
    {
        /// <summary>Campaign ID。大于 0 时精确查询单条，忽略其余过滤条件。</summary>
        [Description("Campaign ID")]
        public long CampaignId { get; set; }

        /// <summary>状态过滤；null 表示不限。</summary>
        [Description("状态过滤")]
        public MailCampaignStatus? Status { get; set; }

        /// <summary>类型过滤；null 表示不限。</summary>
        [Description("类型过滤")]
        public MailType? MailType { get; set; }

        /// <summary>服务器 ID 过滤；≤ 0 表示不限。</summary>
        [Description("服务器 ID")]
        public int ServerId { get; set; }

        /// <summary>渠道 ID 过滤；≤ 0 表示不限。</summary>
        [Description("渠道 ID")]
        public int ChannelId { get; set; }

        /// <summary>最低等级过滤；≤ 0 表示不限。</summary>
        [Description("最低等级")]
        public int MinLevel { get; set; }

        /// <summary>创建时间下限（Unix 秒，UTC）；≤ 0 表示不限。</summary>
        [Description("创建时间下限")]
        public long CreatedFrom { get; set; }

        /// <summary>创建时间上限（Unix 秒，UTC）；≤ 0 表示不限。</summary>
        [Description("创建时间上限")]
        public long CreatedTo { get; set; }

        /// <summary>返回条数上限；≤ 0 表示不限。</summary>
        [Description("返回条数上限")]
        public int Limit { get; set; }
    }
}
