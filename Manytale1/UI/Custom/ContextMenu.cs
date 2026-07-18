using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Manytale
{
    public class ActionListNode
    {
        public List<ActionListNode> nodes;
        public ContextMenu.Action action;
        public string name;
        public int layer = 0;
        public ActionListNode(string name,List<ActionListNode> nodes) 
        {
            this.name = name;
            this.nodes = nodes;
            foreach (ActionListNode node in nodes)
            {
                node.layer = layer + 1;
            }
        }
        public ActionListNode(string name, ContextMenu.Action action)
        {
            this.name = name;
            this.action = action;
        }
    }

    public class ContextMenu : UIElement
    {
        public delegate void Action();
        public List<ActionListNode> nodes;
        int maxWidth = 0;
        public List<Button> buttons = new List<Button>();
        bool firstFrame = true;
        public ContextMenu nextLevel = null;
        public ContextMenu(Handler handler,List<ActionListNode> nodes) : base(handler)
        {
            this.nodes = nodes;
           // Open();
           // OpenNewNode(nodes).Invoke();
        }
        public void Open()
        {
            firstFrame = true;

            nextLevel = null;
            for (int i = 0; i < nodes.Count; i++)
            {
                Button button = new Button(handler);
                button.SetText(nodes[i].name);
                if (nodes[i].action != null)
                {
                    button.onClick += nodes[i].action.Invoke;
                    button.onClick += Close;
                }
                else
                {
                    button.onClick += OpenNewNode(nodes[i].nodes).Invoke;
                }
                
                int l = (int)Fonts.defaultFont.MeasureString(nodes[i].name).X;
                if (l > maxWidth) maxWidth = l;
                AddChild(button);
                buttons.Add(button);
            }
        }
        public void Close()
        {
            if(handler.contextMenu == this)
            {
                handler.contextMenu = null;
            }
            if (parent is ContextMenu)
            {
                ContextMenu parent = (this.parent as ContextMenu);
                parent.nextLevel = null;
                parent.Close();
            }
            if (IsChild(Input.mouseTargeted))
            {
                Input.mouseTargeted = null;
            }
            buttons.Clear();
            childs.Clear();
            if (nextLevel != null)nextLevel.Close();
        }
        public Action OpenNewNode(List<ActionListNode> nodes, bool releative = false)
        {
           // firstFrame = true;
            // Input.mouseTargeted = this;
            Action action = new Action(() =>
            {
                nextLevel = new ContextMenu(handler,nodes);
                nextLevel.position = Input.mouseTargeted.position+new Point(Input.mouseTargeted.size.X,0);
                nextLevel.parent = this;
                nextLevel.Open();

                //  AddChild(nextLevel);
                /*
               // hotbar.Add(new List<Button>());
                if (Input.mouseTargeted != null)
                {
                    if (!releative)
                    {
                        nodePos.Add(Input.mouseTargeted.position + new Point(Input.mouseTargeted.size.X / 2, Input.mouseTargeted.size.Y));
                    }
                    else
                    {
                        nodePos.Add(Input.mouseTargeted.position + new Point(Input.mouseTargeted.size.X, 0));

                    }
                }
                else
                {
                    nodePos.Add(position + new Point(0, 30));
                }
                for (int i = 0; i < nodes.Count; i++)
                {
                    Button button = new Button(handler);
                    ActionListNode node = nodes[i];
                    button.text = node.name;
                    int size = (int)Fonts.defaultFont.MeasureString(node.name).X + 10;
                    if (size > maxWidth) maxWidth = size;
                    if (node.action != null)
                    {
                        button.onClick += node.action.Invoke;
                        button.onClick += Close;
                    }
                    else
                    {
                        button.onClick += OpenNewNode(node.nodes,true).Invoke;
                    }
                    AddChild(button);
                    hotbar[hotbar.Count - 1].Add(button);
                }*/
            });
            return action;
        }
        public override void Update(float deltaTime)
        {
           
            base.Update(deltaTime);
            int x = 0;
            for (int j = 0; j < buttons.Count; j++)
            {
                Button button = buttons[j];
                button.size = new Point(maxWidth, 30);
                button.position = position + new Point(0, x);
                x += button.size.Y;
            }
            size = new Point(maxWidth, x);
            if (!firstFrame && Input.MouseButtonDown(0) && (Input.mouseTargeted == null || !IsChild(Input.mouseTargeted)))
            {
                Close();
            }
            if (nextLevel != null)
            {
                nextLevel.Update(deltaTime);
            }
            firstFrame = false;
            // Input.mouseTargeted = this;

        }
        public override void Draw(float deltaTime)
        {

            Graphic.spriteBatch.Begin();
            base.Draw(deltaTime);
            DrawChilds(deltaTime);
            Graphic.spriteBatch.End();
            if (nextLevel != null)
            {
                nextLevel.Draw(deltaTime);
            }
        }
        
    }
}
