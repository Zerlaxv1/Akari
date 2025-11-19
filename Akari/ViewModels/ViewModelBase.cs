using ReactiveUI;

namespace Akari.ViewModels;

/// <summary>
/// Classe de base pour tous les ViewModels
/// Hérite de ReactiveObject pour la réactivité
/// </summary>
public class ViewModelBase : ReactiveObject, IActivatableViewModel
{
    public ViewModelActivator Activator { get; } = new();
}