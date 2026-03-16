using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Xaml;
using System;

namespace MauiApp11
{
    public partial class MainPage : ContentPage
    {

        public MainPage()
        {
            InitializeComponent();


            RemoteImage.Source = new UriImageSource
            {
                Uri = new Uri("https://preview.redd.it/why-is-larry-so-evil-v0-ty3qlu4swjle1.jpeg?auto=webp&s=41fc3ee5bcec63e5cb4cc69757a812fb80143f47"),
                CachingEnabled = true,
                CacheValidity = TimeSpan.FromDays(7)
            };
        }
}
}
