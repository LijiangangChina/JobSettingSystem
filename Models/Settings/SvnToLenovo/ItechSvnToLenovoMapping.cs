using MiniExcelLibs.Attributes;
using System;

namespace JobSettingSystem.Models.Settings.SvnToLenovo
{
    public  class ItechSvnToLenovoMapping
    {
        [ExcelIgnore]
        public int FId { get; set; }
        /// <summary>
        /// 服务器暂存文件夹唯一名称
        /// </summary>
        [ExcelIgnore]
        public string FShortCode { get; set; } = string.Empty;
        /// <summary>
        /// svn地址
        /// </summary>
        [ExcelColumnName("SVN路径")]
        public string FSvnUrl { get; set; } = string.Empty;
        /// <summary>
        /// lenovo地址
        /// </summary>
        [ExcelColumnName("Lenovo路径")]
        public string FLenovoUrl { get; set; } =string.Empty;
        /// <summary>
        /// 启用 1 禁用 0
        /// </summary>
        [ExcelIgnore]
        public int FStatus { get; set; } = 1;
        [ExcelColumnName("状态")]
        public string FStatusDisplay { get; set; } = string.Empty;
        [ExcelIgnore]
        public DateTime FUpdateTime { get; set; }
        [ExcelIgnore]
        public string FUpdater { get; set; } = string.Empty;

        [ExcelColumnName("上次同步时间")] 
        public DateTime FLenovoLastUpdateTime { get; set; }

        [ExcelIgnore] 
        public string FLenovoLastUpdateTimeDisplay { get; set; } = string.Empty;
    }
}
