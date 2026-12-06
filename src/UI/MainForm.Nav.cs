using System;

namespace ValineOS.Setup.UI
{
    public sealed partial class MainForm
    {
        private void Navigate(int index)
        {
            if (index < 0 || index >= _pages.Count) return;
            _current = index;
            for (int i = 0; i < _pages.Count; i++) _pages[i].Visible = i == index;
            if (_stepLabel != null)
                _stepLabel.Text = (L.IsRussian ? "Шаг " : "Step ") + (index + 1) + (L.IsRussian ? " из " : " of ") +
                                  _pages.Count + "  ·  " + _pages[index].NavTitle;
            if (_stepBar != null) _stepBar.Value = (int)((index + 1) * 100.0 / _pages.Count);
            _back.Enabled = index > 0 && !_review.IsBusy;
            UpdateNext();
            State.Save();
            _pages[index].OnActivated();
        }

        private void SetBusy(bool busy)
        {
            _back.Enabled = !busy && _current > 0;
            _next.Enabled = !busy;
            if (_en != null) _en.Enabled = !busy;
            if (_ru != null) _ru.Enabled = !busy;
            UpdateNext();
        }

        private void UpdateNext()
        {
            if (_next == null) return;
            if (_current == _pages.Count - 1 && _review != null) _next.Text = _review.PrimaryText;
            else _next.Text = L.T("common.next");
            _next.Enabled = _review == null || !_review.IsBusy;
        }
    }
}
