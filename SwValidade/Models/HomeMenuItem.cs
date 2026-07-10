using System;
using System.Collections.Generic;
using System.Text;

namespace SwValidade.Models
{
    public enum MenuItemType
    {
        Browse,
        About
    }
    internal class HomeMenuItem
    {
        public MenuItemType Id { get; set; }

        public string Title { get; set; }
    }
}
