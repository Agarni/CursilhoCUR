using System.ComponentModel;
using CursilhoCUR.Models;

namespace CursilhoCUR.Models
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
