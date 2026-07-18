using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;
using System.Collections.Generic;
using System.Text;

namespace Manytale
{
    public enum ScrollBarType
    {
        Horizontal,
        Vertical,
    }
    public class ScrollBar : UIElement
    {
        public ScrollBarType scrollBarType;
        public Button scroller;
        public bool scrolling;
        Container container;
        
        public Point offset;
        public const int minSize = 10;
        Point mpos;
        Point oldOffset;
        public ScrollBar(Handler handler, Container container, ScrollBarType scrollBarType) : base(handler)
        {
            this.scrollBarType = scrollBarType;

            scroller = new Button(handler);
            scroller.onClick += Scroller_onClick;
            scroller.onKeyUp += Scroller_onKeyUp;
            scroller.parent = this;
            this.container = container;
            
        }     
        public override void Update(float deltaTime)
        {
            if (scrollBarType == ScrollBarType.Vertical)
            {
                scroller.Update(deltaTime);
                if (scrolling)
                {
                    if (scroller.size.Y == minSize)
                    {
                        offset.Y = oldOffset.Y - (mpos.Y - Input.MousePosition().Y);
                        offset.Y = Math.Clamp(offset.Y, 0, container.size.Y - scroller.size.Y);
                        container.offset.Y = offset.Y/(float)(container.size.Y-minSize)*(container.fieldSize.Y-container.size.Y);

                    }
                    else
                    {
                        offset.Y = oldOffset.Y - (mpos.Y - Input.MousePosition().Y);
                        offset.Y = Math.Clamp(offset.Y, 0, container.size.Y - scroller.size.Y);
                        container.offset.Y = offset.Y;
                    }
                }
            }
            if (scrollBarType == ScrollBarType.Horizontal)
            {
                scroller.Update(deltaTime);
                if (scrolling)
                {
                    offset.X = oldOffset.X - (mpos.X - Input.MousePosition().X);
                    offset.X = Math.Clamp(offset.X, 0, container.size.X - minSize);
                    if (container.fieldSize.X > container.size.X)
                    {                   
                        container.offset.X = (int)((offset.X * (container.fieldSize.X - container.size.X)) / (float)(size.X - scroller.size.X));
                    }
                    else
                    {
                        container.offset.X = offset.X;
                    }
                }
            }
            base.Update(deltaTime);

            //Console.WriteLine(scroller.position);

        }
        private void Scroller_onKeyUp()
        {
            scrolling = false;
        }

        private void Scroller_onClick()
        {
           // Console.WriteLine("aaahhh");
            scrolling = true;
            mpos = Input.MousePosition();
            oldOffset = offset;

        }
        
        public override void Draw(float deltaTime)
        {
            base.Draw(deltaTime);
            if (scrollBarType == ScrollBarType.Vertical) DrawVerticalSlider(deltaTime);
            if (scrollBarType == ScrollBarType.Horizontal) DrawHorizontalSlider(deltaTime);

        }
        public void DrawVerticalSlider(float deltaTime)
        {
            scroller.size.X = container.scrollbarWidth;
            if (container.fieldSize.Y > container.size.Y && container.size.Y > minSize)
            {

                scroller.size.Y = (int)((container.size.Y) - (container.fieldSize.Y - container.size.Y));
                //Console.WriteLine(melodiesContainer.size.Y + " " + minSize);
                scroller.size.Y = Math.Clamp(scroller.size.Y, minSize, container.size.Y);
              
                scroller.position = position + offset;
            }
            else
            {
                scroller.position = position;
                scroller.size.Y = container.size.Y;
                offset = new Point(0, 0);
            }
            Graphic.DrawRectangle(position, size, Color.Gray, Color.Black);

            scroller.Draw(deltaTime);
            /*    if (scroller.size.Y != grid.size.Y - pixelSize * 10)
               {
                   int x = 0;
                   if (scrolling) x = 8;
                   Graphic.DrawRectangle(scroller.position, scroller.size, Color.White, Color.Black);

                 }*/
        }
        public void DrawHorizontalSlider(float deltaTime)
        {
            scroller.size.Y = container.scrollbarWidth;
            if (container.fieldSize.X > container.size.X)
            {
                scroller.size.X = (int)((container.size.X) - (container.fieldSize.X - container.size.X));
                offset.X = (int)(container.offset.X * (size.X - scroller.size.X) / (float)(container.fieldSize.X - container.size.X));

            }
            else
            {
               // scroller.position = position;
                scroller.size.X = container.size.X;
               // offset = new Point(0, 0);
            }
            //offset.X = (int)(melodiesContainer.offset.X / (float)((melodiesContainer.fieldSize.X - melodiesContainer.size.X)) * (size.X - scroller.size.X));
            scroller.position = position + new Point(offset.X, 0);
            //Console.WriteLine(melodiesContainer.size.X);
             scroller.size.X = Math.Clamp(scroller.size.X, minSize, container.size.X);

            Graphic.DrawRectangle(position, size, Color.Gray, Color.Black);

            scroller.Draw(deltaTime);
        }
    }

    public class Container : UIElement
    {
        public Point fieldSize;
        public Vector2 offset = new Vector2(0, 0);
        protected int mouseScroll = 0;
        public int scrollbarWidth = pixelSize * 6;
        public ScrollBar verticalScrollBar;
        public ScrollBar horizontalScrollBar = null;

        public bool offsetClamping = true;

        public Container(Handler handler,UIElement parent, Point fieldSize) : base(handler)
        {
            this.parent = parent;
            this.fieldSize = fieldSize;
            onHover += Container_onHover;
            verticalScrollBar = new ScrollBar(handler,this, ScrollBarType.Vertical);

            parent.AddChild(verticalScrollBar);
           
        }
        public void AddHorizontalSlider()
        {
            horizontalScrollBar = new ScrollBar(handler, this, ScrollBarType.Horizontal);
            parent.childs.Add(horizontalScrollBar);
            horizontalScrollBar.parent = parent;
        }
        protected virtual void Container_onHover()
        {
            float delta = Mouse.GetState().ScrollWheelValue - mouseScroll;
            offset.Y += delta * 0.5f;
            mouseScroll = Mouse.GetState().ScrollWheelValue;
            if (offsetClamping)
            {
                offset.Y = MathF.Min(fieldSize.Y - size.Y, offset.Y);
                offset.Y = MathF.Max(0, offset.Y);
                offset.X = MathF.Max(0, offset.X);
            }
            ScrollBar scrollBar = verticalScrollBar;
            if (scrollBar.scroller.size.Y == ScrollBar.minSize)
            {
                scrollBar.offset.Y = (int)(offset.Y / (float)(fieldSize.Y - size.Y) * (scrollBar.size.Y - ScrollBar.minSize));
            }
            else
            {
                verticalScrollBar.offset.Y = (int)offset.Y;
            }
        }

        public override void Update(float deltaTime)
        {
            base.Update(deltaTime);
            if (offsetClamping)
            {
                verticalScrollBar.Update(deltaTime);
            }
            if (IsChild(Input.mouseTargeted))
            {
                Container_onHover();
            }
        }

        public override void Draw(float deltaTime)
        {

            verticalScrollBar.position = new Point(position.X + size.X, position.Y);
            verticalScrollBar.size = new Point(scrollbarWidth, size.Y);

            if (horizontalScrollBar != null)
            {
                horizontalScrollBar.position = new Point(position.X, position.Y + size.Y);
                horizontalScrollBar.size = new Point(size.X, scrollbarWidth);
            }
            base.Draw(deltaTime);
            
            Graphic.DrawRectangle(position, size, Color.White, Color.Black, 1);
            if (offsetClamping)
            {
               // verticalScrollBar.Draw(deltaTime);
            }

        }
        public virtual void DrawInContainer(float deltaTime)
        {

        }
      
        public override void FreeDraw(float deltaTime)
        {
            var sp = Graphic.spriteBatch;

            var graph = Graphic.application.GraphicsDevice;

            sp.Begin(rasterizerState: RasterizerState.CullNone,samplerState: SamplerState.PointClamp, transformMatrix: Matrix.CreateTranslation(-position.X, -position.Y, 0));

            graph.Viewport = new Viewport(position.X, position.Y, size.X, size.Y);

            DrawInContainer(deltaTime);

            DrawChilds(deltaTime);

            sp.End();

            graph.Viewport = new Viewport(0, 0, Graphic.application.WindowSize.X, Graphic.application.WindowSize.Y);

            base.FreeDraw(deltaTime);


        }
    }
}
