module MainForm

open System.Windows.Forms
open Models

let create () : Form =
    let form = new Form(Text = "Contact Manager", Width = 760, Height = 460)

    let root = new TableLayoutPanel(Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2)
    root.Padding <- Padding(8)
    root.RowStyles.Add(new RowStyle(SizeType.Absolute, 76.0f)) |> ignore
    root.RowStyles.Add(new RowStyle(SizeType.Percent, 100.0f)) |> ignore

    let inputPanel =
        new TableLayoutPanel(Dock = DockStyle.Fill, ColumnCount = 4, RowCount = 2)

    inputPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 34.0f)) |> ignore
    inputPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25.0f)) |> ignore
    inputPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 26.0f)) |> ignore
    inputPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 15.0f)) |> ignore
    inputPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 24.0f)) |> ignore
    inputPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100.0f)) |> ignore

    let nameLabel = new Label(Text = "Name", Dock = DockStyle.Fill)
    let phoneLabel = new Label(Text = "Phone", Dock = DockStyle.Fill)
    let emailLabel = new Label(Text = "Email (optional)", Dock = DockStyle.Fill)
    let nameInput = new TextBox(Dock = DockStyle.Fill)
    let phoneInput = new TextBox(Dock = DockStyle.Fill)
    let emailInput = new TextBox(Dock = DockStyle.Fill)
    let addButton = new Button(Text = "Add contact", Dock = DockStyle.Fill)

    inputPanel.Controls.Add(nameLabel, 0, 0) |> ignore
    inputPanel.Controls.Add(phoneLabel, 1, 0) |> ignore
    inputPanel.Controls.Add(emailLabel, 2, 0) |> ignore
    inputPanel.Controls.Add(nameInput, 0, 1) |> ignore
    inputPanel.Controls.Add(phoneInput, 1, 1) |> ignore
    inputPanel.Controls.Add(emailInput, 2, 1) |> ignore
    inputPanel.Controls.Add(addButton, 3, 1) |> ignore

    let list = new ListView(Dock = DockStyle.Fill, View = View.Details, FullRowSelect = true)
    list.Columns.Add("Name", 220) |> ignore
    list.Columns.Add("Phone", 180) |> ignore
    list.Columns.Add("Email", 280) |> ignore

    root.Controls.Add(inputPanel, 0, 0) |> ignore
    root.Controls.Add(list, 0, 1) |> ignore
    form.Controls.Add(root)

    let book = ref emptyBook

    match Storage.loadContacts() with
    | Ok savedContacts ->
        book.Value <- savedContacts
    | Error error ->
        addButton.Enabled <- false
        MessageBox.Show(error, "Could not load contacts") |> ignore

    let refresh () =
        list.Items.Clear()

        book.Value
        |> Map.iter (fun _ contact ->
            let item = new ListViewItem(contact.Name)
            item.SubItems.Add(contact.Phone) |> ignore
            item.SubItems.Add(contact.Email) |> ignore
            list.Items.Add(item) |> ignore)

    addButton.Click.Add(fun _ ->
        match AddContact.addContact book.Value nameInput.Text phoneInput.Text emailInput.Text with
        | Error error ->
            MessageBox.Show(error, "Could not add contact") |> ignore
        | Ok updatedBook ->
            match Storage.saveContacts updatedBook with
            | Error error ->
                MessageBox.Show(error, "Could not save contacts") |> ignore
            | Ok () ->
                book.Value <- updatedBook
                refresh ()
                nameInput.Clear()
                phoneInput.Clear()
                emailInput.Clear()
                MessageBox.Show("Contact added successfully.", "Contact added") |> ignore)

    refresh ()
    form
