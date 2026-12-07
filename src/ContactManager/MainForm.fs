module MainForm

open System.Windows.Forms
open Models

let create () : Form =
    let form = new Form(Text = "Contact Manager", Width = 640, Height = 420)

    let list = new ListView(Dock = DockStyle.Fill, View = View.Details, FullRowSelect = true)
    list.Columns.Add("Name", 180) |> ignore     
    list.Columns.Add("Phone", 140) |> ignore
    list.Columns.Add("Email", 240) |> ignore
    form.Controls.Add list

    let book = ref emptyBook

    let sample = { Id = nextId book.Value; Name = "Nada Ahmed"; Phone = "01020917104"; Email = "Nadaahmed0100@gmail.com" }
    book.Value <- book.Value |> Map.add sample.Id sample

    let refresh () =
        list.Items.Clear()
        book.Value
        |> Map.iter (fun _ c ->                       
            let item = new ListViewItem(c.Name)
            item.SubItems.Add(c.Phone) |> ignore
            item.SubItems.Add(c.Email) |> ignore
            list.Items.Add item |> ignore)

    refresh ()
    form