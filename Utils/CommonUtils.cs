using DevExpress.Utils;
using DevExpress.XtraGrid.Views.Grid;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace JobSettingSystem.Utils
{
    public static class CommonUtils
    {
        public static void SetGridCenter(DevExpress.XtraGrid.Views.Grid.GridView gdv)
        {
            for (int i = 0; i < gdv.Columns.Count; i++)
            {
                gdv.Columns[i].AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
                gdv.Columns[i].AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;

            }
        }

  

        public static void SetdataGridView(GridView gridView)
        {
            gridView.Appearance.OddRow.BackColor = Color.White;  // 设置奇数行颜色 // 默认也是白色 可以省略 
            gridView.OptionsView.EnableAppearanceOddRow = true;   // 使能 // 和和上面绑定 同时使用有效 
            gridView.Appearance.EvenRow.BackColor = Color.FromArgb(226, 237, 234);// Color.WhiteSmoke; // 设置偶数行颜色 
            gridView.OptionsView.EnableAppearanceEvenRow = true;   // 使能 // 和和上面绑定 同时使用有效
            gridView.Appearance.FocusedRow.BackColor = Color.FromArgb(169, 169, 255);// Color.FromArgb(123, 104, 238);
            gridView.Appearance.SelectedRow.BackColor = Color.FromArgb(169, 169, 255);
            gridView.Appearance.HideSelectionRow.BackColor = Color.FromArgb(169, 169, 255);
            gridView.OptionsView.ShowGroupPanel = false;
            gridView.IndicatorWidth = 40;
            gridView.OptionsBehavior.Editable = true;
            gridView.RowHeight = 30;
            gridView.OptionsFind.AllowFindPanel = false;
            gridView.OptionsClipboard.AllowCopy = DefaultBoolean.False;

            // gridView.ColumnPanelRowHeight = 40;//列高
            gridView.OptionsFilter.ColumnFilterPopupMode = DevExpress.XtraGrid.Columns.ColumnFilterPopupMode.Default;
            gridView.CustomDrawRowIndicator += new DevExpress.XtraGrid.Views.Grid.RowIndicatorCustomDrawEventHandler(gridView1_CustomDrawRowIndicator);

        }

        /// <summary>  
        /// 设置girid为每一列都模糊搜索  
        /// </summary>  
        /// <param name="gdv"></param>  
        public static void SetGridFilter(DevExpress.XtraGrid.Views.Grid.GridView gdv)
        {
            gdv.OptionsView.ShowAutoFilterRow = true;
            //gdv.OptionsFilter.AllowMultiSelectInCheckedFilterPopup = true;  
            foreach (DevExpress.XtraGrid.Columns.GridColumn item in gdv.Columns)
            {
                item.OptionsFilter.AutoFilterCondition = DevExpress.XtraGrid.Columns.AutoFilterCondition.Contains;   //筛选条件设置为包含    
                item.OptionsFilter.FilterPopupMode = DevExpress.XtraGrid.Columns.FilterPopupMode.CheckedList;//设置为过滤是可以多选  
            }
        }

        private static void gridView1_CustomDrawRowIndicator(object sender, DevExpress.XtraGrid.Views.Grid.RowIndicatorCustomDrawEventArgs e)
        {
            GridView gridView = (GridView)sender;
            //设置显示行号样式，文字居中，也可根据e.Info.Appearance设置其他属性
            e.Info.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            if (e.RowHandle >= 0)
                e.Info.DisplayText = (e.RowHandle + 1).ToString();//显示行号}
            else
            {
                if (e.Info.Kind == DevExpress.Utils.Drawing.IndicatorKind.Header)
                {
                    if (gridView.RowCount > 0)
                        e.Info.DisplayText = gridView.RowCount.ToString();//显示总数
                    else
                        e.Info.DisplayText = "";


                }

            }

        }
        /// <summary>
        /// string to int 
        /// </summary>
        /// <param name="s1"></param>
        /// <returns></returns>
        public static int ToInt(this string s1)
        {
            if (string.IsNullOrWhiteSpace(s1))
            {
                return 0;
            }

            int.TryParse(s1, out var result);
            return result;
        }
        public static List<T> DataTableToList<T>(this DataTable dt)
        {
            List<T> list = new List<T>();
            if (dt != null && dt.Rows.Count > 0)
                foreach (DataRow row in dt.Rows)
                {
                    list.Add(row.ToModel<T>());
                }
            return list; //Return
        }
        private static T ToModel<T>(this DataRow dr)
        {
            T t = Activator.CreateInstance<T>(); //创建实例           
            PropertyInfo[] pi = t.GetType().GetProperties();//取类的属性
            //属性赋值
            foreach (PropertyInfo p in pi)
            {
                if (dr.Table.Columns.Contains(p.Name) && !string.IsNullOrEmpty(dr[p.Name].ToString()))
                {
                    p.SetValue(t, ChangeType(dr[p.Name], p.PropertyType), null);
                }
            }

            return t; //Return
        }

        private static object ChangeType(object value, Type convertsionType)
        {
            //判断convertsionType类型是否为泛型，因为nullable是泛型类,
            if (convertsionType.IsGenericType &&
                //判断convertsionType是否为nullable泛型类
                convertsionType.GetGenericTypeDefinition() == typeof(Nullable<>))
            {
                if (value == null || value.ToString().Length == 0)
                {
                    return null;
                }

                //如果convertsionType为nullable类，声明一个NullableConverter类，该类提供从Nullable类到基础基元类型的转换
                NullableConverter nullableConverter = new NullableConverter(convertsionType);
                //将convertsionType转换为nullable对的基础基元类型
                convertsionType = nullableConverter.UnderlyingType;
            }
            return Convert.ChangeType(value, convertsionType);
        }

        public static DataTable ToDataTable<T>(this List<T> modelList)
        {
            if (modelList == null || modelList.Count == 0)
            {
                return null;
            }
            DataTable dt = CreateData(modelList[0]);//创建表结构

            foreach (T model in modelList)
            {
                DataRow dataRow = dt.NewRow();
                foreach (PropertyInfo propertyInfo in typeof(T).GetProperties())
                {
                    dataRow[propertyInfo.Name] = propertyInfo.GetValue(model, null);
                }
                dt.Rows.Add(dataRow);
            }
            return dt;
        }
        /// <summary>
        /// 根据实体类得到表结构
        /// </summary>
        /// <param name="model">实体类</param>
        /// <returns></returns>
        private static DataTable CreateData<T>(T model)
        {
            DataTable dataTable = new DataTable(typeof(T).Name);
            foreach (PropertyInfo propertyInfo in typeof(T).GetProperties())
            {
                dataTable.Columns.Add(new DataColumn(propertyInfo.Name, propertyInfo.PropertyType));
            }
            return dataTable;
        }
    }
}
