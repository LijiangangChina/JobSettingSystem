using System;

namespace JobSettingSystem.Models.Settings.SvnToLenovo
{
    public  class ItechSvnToLenovoSyncInfo
    {
        public int FId { get; set; }
        /// <summary>
        /// mapping表id
        /// </summary>
        public int FMappingId { get; set; }
        /// <summary>
        /// 文件名称
        /// </summary>
        public string FFileName { get; set; } = null!;
        /// <summary>
        /// 文件所处文件夹
        /// </summary>
        public string FFileFolder { get; set; } = null!;
        public DateTime FUpdateTime { get; set; }
        /// <summary>
        /// 上传至Lenovo的文件的修改时间
        /// </summary>
        public DateTime FModifyTime { get; set; }

        public string FFileKind { get; set; } = null!;

        public string FLenovoFileId { get; set; } = null!;

        public int FLenovoSpaceId { get; set; }
    }
}
