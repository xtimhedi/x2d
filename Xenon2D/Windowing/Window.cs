using SDL;
using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

namespace Xenon2D.Windowing
{
    public unsafe class Window
    {
        public Window(string title, int w, int h)
        {
            GM_Window = SDL3.SDL_CreateWindow(title, w, h, SDL_WindowFlags.SDL_WINDOW_RESIZABLE);
        }
        public SDL_Window* GM_Window;
        public Vector2 Position
        {
            get
            {
                int x = 0;
                int y = 0;
                SDL3.SDL_GetWindowPosition(GM_Window, &x, &y);
                return new(x, y);
            }
            set
            {
                SDL3.SDL_SetWindowPosition(GM_Window, (int)value.X, (int)value.Y);
            }
        }
        public Vector2 Size
        {
            get
            {
                int x = 0;
                int y = 0;
                SDL3.SDL_GetWindowSize(GM_Window, &x, &y);
                return new(x, y);
            }
            set
            {
                SDL3.SDL_SetWindowSize(GM_Window, (int)value.X, (int)value.Y);
            }
        }
        public string Title
        {
            get
            {
                return SDL3.SDL_GetWindowTitle(GM_Window);
            }
            set
            {
                SDL3.SDL_SetWindowTitle(GM_Window, value);
            }
        }
        public bool thisRunning = false;
    }
}
