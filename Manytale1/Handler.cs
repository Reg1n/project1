
using Manytale.UI;
using Manytale1.MapRender;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

using System;
using System.Collections.Generic;
namespace Manytale
{
    public class Handler : UIElement
    {
        public Application app;
        public UIElement focusedItem;
        public ContextMenu contextMenu;
        public Rectangle stretchSize;

        
        public UIWindow activeWindow;

 
        public string trackName = "Track-dev";

        public Chunk chunk;
        public Camera camera;

        public Handler(Application app) : base(null)
        {
            this.app = app;
            camera = new Camera(this);
            Console.WriteLine("aa");
            chunk = new Chunk(this);
            chunk.Awake();
            Console.WriteLine("finish6");
        }
        public void CreateWindow(Point position,UIWindow window)
        {
            window.position = position;
            AddChild(window);
        }
        public int GetBlock(Vector3 pos)
        {
            if (pos.X >= 0 && pos.X < Chunk.width &&
                pos.Y >= 0 && pos.Y < Chunk.width &&
                pos.Z >= 0 && pos.Z < Chunk.width)
            {
                return chunk.blocks[Chunk.index((int)pos.X, (int)pos.Y, (int)pos.Z)];
            }
            else return 0;
        }
        public void Update(float deltaTime)
        {
            if (childs.Count > 0)
            {
                UIElement uIElement = childs[childs.Count - 1];
                if (new Rectangle(uIElement.position, uIElement.size).Contains(Input.MousePosition())
                    && (Input.mouseTargeted == null || !Input.mouseTargeted.HasParent(uIElement)))
                {
                    Input.mouseTargeted = uIElement;
                }
                if (contextMenu != null && new Rectangle(contextMenu.position, contextMenu.size).Contains(Input.MousePosition()))
                {
                    Input.mouseTargeted = contextMenu;
                }
            }
            for (int i = childs.Count - 1; i >= 0; i--)
            {
                UIElement uIElement = childs[i];
                uIElement.Update(deltaTime);
            }
            if (contextMenu != null)
            {
                contextMenu.Update(deltaTime);
            }
            //float d = 0.96f;
            //if (Input.KeyPressed(Keys.OemPlus)) camera.approximation *= d;
            
            //if (Input.KeyPressed(Keys.OemMinus)) camera.approximation /= d;

            Vector2 move = new Vector2();
            if (Input.KeyPressed(Keys.W)) move.Y = -1;

            if (Input.KeyPressed(Keys.S)) move.Y = 1;

            if (Input.KeyPressed(Keys.A)) move.X = -1;
           
            if (Input.KeyPressed(Keys.D)) move.X = 1;
            move /= camera.approximation;
            move *= 5;
            camera.position += move;

            chunk.Update(deltaTime);

        }
        public void OpenContextMenu(ContextMenu contextMenu)
        {
            if (contextMenu == this.contextMenu)
            {
                this.contextMenu.Close();
                this.contextMenu = null;
                return;
            }
            else 
            {
                if (this.contextMenu != null)
                {
                    this.contextMenu.Close();
                }
                this.contextMenu = contextMenu;
                this.contextMenu.position = Input.mouseTargeted.position + new Point(0,Input.mouseTargeted.size.Y);
                this.contextMenu.Open();
            }

            

        }
        public override void Draw(float deltaTime)
        {    
            for (int i = 0; i < childs.Count; i++)
            {
                UIElement uIElement = childs[i];
                uIElement.Draw(deltaTime);
            }

            app._spriteBatch.Begin(samplerState: SamplerState.PointClamp);

            chunk.Draw(deltaTime);

            app._spriteBatch.End();

            if (contextMenu != null)
            {
                contextMenu.Draw(deltaTime);
            }
        }
    }
}
