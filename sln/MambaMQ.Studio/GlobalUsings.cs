global using System;
global using System.Linq;
global using System.Text;
global using System.Threading;
global using System.Reflection;
global using System.Globalization;
global using System.ComponentModel;
global using System.Threading.Tasks;
global using System.Collections.Generic;
global using System.Collections.ObjectModel;
global using System.Diagnostics.CodeAnalysis;

global using Microsoft.Extensions.DependencyInjection;

global using Avalonia;
global using Avalonia.Input;
global using Avalonia.Media;
global using Avalonia.Layout;
global using Avalonia.Controls;
global using Avalonia.Threading;
global using Avalonia.VisualTree;
global using Avalonia.Markup.Xaml;
global using Avalonia.Interactivity;
global using Avalonia.Input.Platform;
global using Avalonia.Data.Converters;
global using Avalonia.Controls.Templates;
global using Avalonia.Controls.Primitives;
global using Avalonia.Controls.ApplicationLifetimes;

global using CommunityToolkit.Mvvm.Input;
global using CommunityToolkit.Mvvm.ComponentModel;

global using MambaMQ.Studio.Views;
global using MambaMQ.Studio.Models;
global using MambaMQ.Studio.Controls;
global using MambaMQ.Studio.Behaviors;
global using MambaMQ.Studio.ViewModels;

global using MambaMQ.Studio.Persistence.Models;

global using MambaMQ.Studio.Infrastructure.Client;
global using MambaMQ.Studio.Infrastructure.Options;
global using MambaMQ.Studio.Infrastructure.Extensions;
global using MambaMQ.Studio.Infrastructure.Client.Factories;
global using MambaMQ.Studio.Infrastructure.Services.Abstractions;

global using MambaMQ.Protocol.Enums;
global using MambaMQ.Protocol.Responses;
global using MambaMQ.Protocol.Responses.Models.Queues;
global using MambaMQ.Protocol.Responses.Models.Messages;
global using MambaMQ.Protocol.Responses.Models.Exchanges;
