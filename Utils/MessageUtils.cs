using System.Windows.Forms;

namespace JobSettingSystem.Utils
{
    public class MessageUtil
    {
        ///  /// 显示一般的提示信息

        ///  /// 提示信息

        public static DialogResult ShowTips(string message)

        {
            return DevExpress.XtraEditors.XtraMessageBox.Show(message, "提示信息", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        ///  /// 显示警告信息

        ///  /// 警告信息
        public static DialogResult ShowWarning(string message)

        {
            return DevExpress.XtraEditors.XtraMessageBox.Show(message, "警告信息", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        ///  /// 显示错误信息

        ///  /// 错误信息

        public static DialogResult ShowError(string message)
        {
            return DevExpress.XtraEditors.XtraMessageBox.Show(message, "错误信息", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        ///  /// 显示询问用户信息，并显示错误标志

        ///  /// 错误信息
        public static DialogResult ShowYesNoAndError(string message)

        {
            return DevExpress.XtraEditors.XtraMessageBox.Show(message, "错误信息", MessageBoxButtons.YesNo, MessageBoxIcon.Error);
        }

        ///  /// 显示询问用户信息，并显示提示标志

        ///  /// 错误信息
        public static DialogResult ShowYesNoAndTips(string message)

        {
            return DevExpress.XtraEditors.XtraMessageBox.Show(message, "提示信息", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
        }

        ///  /// 显示询问用户信息，并显示警告标志

        ///  /// 警告信息

        public static DialogResult ShowYesNoAndWarning(string message)
        {
            return DevExpress.XtraEditors.XtraMessageBox.Show(message, "警告信息", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
        }

        ///  /// 显示询问用户信息，并显示提示标志

        ///  /// 错误信息
        public static DialogResult ShowYesNoCancelAndTips(string message)

        {
            return DevExpress.XtraEditors.XtraMessageBox.Show(message, "提示信息", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Information);
        }
    }
}
