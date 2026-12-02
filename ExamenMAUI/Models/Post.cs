using ExamenMAUI.Helpers;
using System;
using System.Collections.Generic;
using System.Text;

namespace ExamenMAUI.Models
{
    public class Post : NotifyBase
    {
        private int userId;
        private int id;
        private string title;
        private string body;

        public int UserId {
            get => userId;
            set
            {
                userId = value;
                OnPropertyChanged(nameof(UserId));
            }
        }
        public int Id {
            get => id;
            set
            {
                id = value;
                OnPropertyChanged(nameof(Id));
            }
        }
        public string Title {
            get => title;
            set
            {
                title = value;
                OnPropertyChanged(nameof(Title));
            }
        }
        public string Body {
            get => body;
            set
            {
                body = value;
                OnPropertyChanged(nameof(Body));
            }
        }
    }
}
