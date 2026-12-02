using ExamenMAUI.Helpers;
using ExamenMAUI.Models;
using ExamenMAUI.Services;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;
using System.Windows.Input;

namespace ExamenMAUI.ViewModels
{
    public class ViewModelPost : NotifyBase
    {
        private ObservableCollection<Post> _posts;
        public ObservableCollection<Post> Posts { get => _posts; set => _posts = value; }

        private Post postSeleccionado;
        public Post PostSeleccionado
        {
            get => postSeleccionado;
            set
            {
                postSeleccionado = value;
                OnPropertyChanged(nameof(PostSeleccionado));
            }
        }
        public ICommand EliminarPost { get; }
        private readonly IPostService _postService;

        public ViewModelPost(IPostService postService)
        {
            EliminarPost = new Command(eliminarPost);
            _postService = postService;
            Posts = new ObservableCollection<Post>();
            cargarPosts();
        }

        public async void cargarPosts()
        {
            var listaPosts = await _postService.GetPostsAsync();
            foreach (var item in listaPosts)
            {
                Posts.Add(item);
            }
        }

        public async void eliminarPost()
        {
            if (PostSeleccionado == null)
            {
                await Shell.Current.DisplayAlertAsync("Información", "Para poder eliminar un post es necesario que lo seleccione.", "Ok");
                return;
            }
            else
            {
                var respuesta = await Shell.Current.DisplayAlertAsync("Aviso", "Esta seguro que desea borrar el post seleccionado.", "Sí", "No");
                if (respuesta)
                {
                    Posts.Remove(PostSeleccionado);
                    PostSeleccionado = null;
                }
            }
        }
    }
}
