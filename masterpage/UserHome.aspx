<%@ Page Title="" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="UserHome.aspx.cs" Inherits="masterpage.UserHome" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <style>
        /* Page background and layout */
        body {
            background-color: #f7f8fa;
            font-family: 'Segoe UI', sans-serif;
        }

        .category-container {
            display: flex;
            flex-wrap: wrap;
            justify-content: center;
            gap: 30px;
            padding: 40px 20px;
        }

        /* Card style for each item */
        .category-card {
            background-color: #fff;
            border-radius: 12px;
            box-shadow: 0 4px 10px rgba(0, 0, 0, 0.1);
            transition: all 0.3s ease;
            width: 240px;
            text-align: center;
            padding: 20px;
        }

        .category-card:hover {
            transform: translateY(-8px);
            box-shadow: 0 8px 20px rgba(0, 0, 0, 0.15);
        }

        .category-card img {
            width: 100%;
            height: 160px;
            object-fit: cover;
            border-radius: 10px;
        }

        .category-name {
            font-size: 18px;
            font-weight: 600;
            color: #333;
            margin-top: 12px;
        }

        .category-description {
            font-size: 14px;
            color: #666;
            margin-top: 6px;
        }
    </style>

    <div class="category-container">
        <asp:DataList ID="DataList1" runat="server" RepeatDirection="Horizontal" RepeatColumns="4" CellPadding="10" CellSpacing="10">
            <ItemTemplate>
                <div class="category-card">
                    <asp:ImageButton 
                        ID="ImageButton1" 
                        runat="server" 
                        ImageUrl='<%# Eval("category_image") %>' 
                        CommandArgument='<%# Eval("category_id") %>' 
                        OnCommand="ImageButton1_Command"
                        AlternateText='<%# Eval("category_name") %>' Height="200px" Width="200px" />
                    
                    <div class="category-name">
                        <%# Eval("category_name") %>
                    </div>
                    <div class="category-description">
                        <%# Eval("category_description") %>
                    </div>
                </div>
            </ItemTemplate>
        </asp:DataList>
    </div>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder2" runat="server">
</asp:Content>
