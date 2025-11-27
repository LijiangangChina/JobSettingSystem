using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraSplashScreen;
using DevExpress.XtraWaitForm;
using JobSettingSystem.Models.Settings.SvnToLenovo;
using JobSettingSystem.Utils;
using JobSettingSystem.Utils.CrmApi;
using MiniExcelLibs;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace JobSettingSystem.ChildForm
{
    public partial class ChildFormSettingsSvnToLenovo : Form
    {
        private readonly SqlHelper _sqlHelper =
            new SqlHelper(ConfigurationManager.ConnectionStrings["DefaultConnection"]?.ConnectionString);

        public ChildFormSettingsSvnToLenovo()
        {
            InitializeComponent();
        }

        private void ChildFormSettingsSvnToLenovo_Load(object sender, System.EventArgs e)
        {
            CommonUtils.SetdataGridView(gvSettingSvnToLenovo);
            CommonUtils.SetGridFilter(gvSettingSvnToLenovo);
            gvSettingSvnToLenovo.OptionsSelection.MultiSelect = true; //多选
            gvSettingSvnToLenovo.OptionsSelection.MultiSelectMode = GridMultiSelectMode.CheckBoxRowSelect; //复选框
            gvSettingSvnToLenovo.OptionsView.RowAutoHeight = true;
            RefreshData();
        }

        private void RefreshData()
        {
            try
            {
                var data = _sqlHelper.Query<ItechSvnToLenovoMapping>(SvnToLenovoSql.GetSvnToLenovoMapping());
                var dataTable = data.ToDataTable();
                gcSettingSvnToLenovo.DataSource = dataTable;
            }
            catch (Exception ex)
            {
                MessageUtil.ShowTips(ex.Message);
            }

        }

        private void btnAdd_Click(object sender, System.EventArgs e)
        {
            try
            {
                using FolderBrowserDialog folderBrowserDialog = new FolderBrowserDialog();
                DialogResult result = folderBrowserDialog.ShowDialog();
                if (result == DialogResult.OK)
                {
                    string selectedPath = Path.Combine(folderBrowserDialog.SelectedPath, "映射关系导入模板.xlsx");
                    MiniExcel.SaveAs(selectedPath,
                        new List<ItechSvnToLenovoMapping>());
                    MessageUtil.ShowTips(@"模板导出成功");
                }
            }
            catch (Exception ex)
            {
                MessageUtil.ShowTips(ex.Message);
            }
        }

        private List<ItechSvnToLenovoMapping> GetMappingData(bool isAll = false)
        {
            panel1.Focus();
            var tempData = gcSettingSvnToLenovo.DataSource as DataTable;
            tempData?.AcceptChanges();
            var rows = gvSettingSvnToLenovo.GetSelectedRows();
            List<int> idList = new List<int>();
            foreach (var i in rows)
            {
                var id = gvSettingSvnToLenovo.GetRowCellValue(i, "FId").ToString().ToInt(); //序列号
                idList.Add(id);
            }

            var tempDataList = tempData.DataTableToList<ItechSvnToLenovoMapping>();
            var selectItems = tempDataList
                .Where(q => idList.Contains(q.FId)).ToList();

            return isAll ? tempDataList : selectItems;
        }

        private void btnEnable_Click(object sender, EventArgs e)
        {
            OperateStatus(1);
        }

        private void OperateStatus(int status)
        {
            var dr = MessageUtil.ShowYesNoAndTips("请确认操作");
            if (dr != DialogResult.Yes)
                return;
            try
            {
                var selectData = GetMappingData();
                if (selectData.Count == 0)
                    return;
                var idStr = string.Join(",", selectData.Where(q => q.FStatus != status).Select(q => q.FId));
                _sqlHelper.Execute(SvnToLenovoSql.UpdateSvnToLenovoMappingStatus(idStr, status));
                RefreshData();
            }
            catch (Exception ex)
            {
                MessageUtil.ShowTips(ex.Message);
            }
        }

        private void btnDisable_Click(object sender, EventArgs e)
        {
            OperateStatus(0);
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            var dr = MessageUtil.ShowYesNoAndTips("请确认操作");
            if (dr != DialogResult.Yes)
                return;
            try
            {
                var selectData = GetMappingData();
                if (selectData.Count == 0)
                    return;
                if (selectData.Any(q => !string.IsNullOrWhiteSpace(q.FLenovoLastUpdateTimeDisplay)))
                {
                    throw new Exception("选中数据中已有被同步至联想云盘，删除会导致同步异常，无法执行删除操作");
                }

                var idStr = string.Join(",", selectData.Select(q => q.FId));
                _sqlHelper.Execute(SvnToLenovoSql.DeleteSvnToLenovoMapping(idStr));
                RefreshData();
            }
            catch (Exception ex)
            {
                MessageUtil.ShowTips(ex.Message);
            }
        }

        private void btnExport_Click(object sender, EventArgs e)
        {
            try
            {
                using FolderBrowserDialog folderBrowserDialog = new FolderBrowserDialog();
                DialogResult result = folderBrowserDialog.ShowDialog();
                if (result == DialogResult.OK)
                {
                    string selectedPath = Path.Combine(folderBrowserDialog.SelectedPath, "SVN至Lenovo映射数据.xlsx");
                    MiniExcel.SaveAs(selectedPath,
                        GetMappingData(true));
                    MessageUtil.ShowTips(@"数据导出成功");
                }
            }
            catch (Exception ex)
            {
                MessageUtil.ShowTips(ex.Message);
            }
        }

        private void btnQuery_Click(object sender, EventArgs e)
        {
            RefreshData();
        }

        private void btnImport_Click(object sender, EventArgs e)
        {
            try
            {
                using OpenFileDialog openFileDialog = new OpenFileDialog();
                openFileDialog.Filter =@"Excel Files|*.xlsx;*.xls";
                DialogResult result = openFileDialog.ShowDialog();
                if (result == DialogResult.OK)
                {
                    string filePath = openFileDialog.FileName;
                    var importData = MiniExcel.Query<ItechSvnToLenovoMapping>(filePath).ToList();
                    if (importData.Count == 0)
                    {
                        throw new Exception("导入数据不能为空");
                    }
                    importData = importData.Where(q => !string.IsNullOrWhiteSpace(q.FSvnUrl)
                                                     && !string.IsNullOrWhiteSpace(q.FLenovoUrl)).ToList();
                    //校验导入数据重复项
                    bool hasDuplicates = importData
                        .GroupBy(x => new { x.FSvnUrl, x.FLenovoUrl })
                        .Any(g => g.Count() > 1);
                    if(hasDuplicates)
                        throw new Exception("导入数据中存在重复的SVN路径和Lenovo路径组合，请检查后重新导入");
                    var allData = GetMappingData(true);                                                   
                  
                    _sqlHelper.UseTransaction((conn, tran) =>
                        {
                            List<string> insertItems = new List<string>();
                            foreach (var item in importData)
                            {
                               if(allData.Any(q=>q.FSvnUrl == item.FSvnUrl&&q.FLenovoUrl == item.FLenovoUrl))
                                   continue;
                               item.FShortCode = Guid.NewGuid().ToString();
                               if (item.FLenovoUrl.StartsWith("/"))
                               {
                                   item.FLenovoUrl = item.FLenovoUrl.Trim().TrimStart('/');
                               }
                               item.FSvnUrl = item.FSvnUrl.Trim();
                               item.FStatus = 0; //默认禁用
                               insertItems.Add(SvnToLenovoSql.InsertSvnToLenovoMapping(item));
                            }
                            return _sqlHelper.Execute(string.Join(";", insertItems));
                        }
                    );

                    RefreshData();
                }
            }catch (Exception ex)
            {
                MessageUtil.ShowTips(ex.Message);
            }
        }

        private void btnSync_Click(object sender, EventArgs e)
        {
            var dr = MessageUtil.ShowYesNoAndTips("请确认操作(如果后台正在执行同步操作，本次手动同步将被忽略)");
            if (dr != DialogResult.Yes)
                return;

            var selectData = GetMappingData();
            if (selectData.Count == 0)
                return;
            if (selectData.Count != 1)
                throw new Exception("同步操作耗时较长，仅允许手动单条执行");
            if (selectData.Any(q => q.FStatus == 0))
                throw new Exception("选中数据尚未启用");
            try
            {
                SplashScreenManager.ShowDefaultWaitForm("请稍候", "正在处理...");
                CrmHttpHelper crmHttpHelper = new CrmHttpHelper();
                var result = crmHttpHelper.HttpPost<List<int>, CrmApiResponse<bool>>(CrmApiUrl.SyncSvnToLenovo,
                    selectData.Select(q => q.FId).ToList());
                if (result == null || result.ErrorCode != 0)
                {
                    throw new Exception("同步失败,请联系开发人员");
                }

                if (result.Data)
                {
                    MessageUtil.ShowTips("同步成功");
                    RefreshData();
                }
                else
                {
                    throw new Exception(result.Message);
                }

            }
            catch (Exception ex)
            {
                MessageUtil.ShowTips(ex.Message);
            }
            finally
            {
                SplashScreenManager.CloseDefaultWaitForm();
            }
        }

        private void backgroundWorker1_DoWork(object sender, System.ComponentModel.DoWorkEventArgs e)
        {

        }
    }
}
