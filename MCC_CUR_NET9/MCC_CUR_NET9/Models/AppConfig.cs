using System.ComponentModel;
using MCC_CUR_NET9.Models;

namespace MCC_CUR_NET9.Models
{
    public class AppConfig : INotifyPropertyChanged
    {
        private Cursilho? cursilhoPadrao;
        public Cursilho? CursilhoPadrao
        {
            get => cursilhoPadrao;
            set
            {
                if (cursilhoPadrao != value)
                {
                    cursilhoPadrao = value;
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(CursilhoPadrao)));
                }
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;
    }
}
