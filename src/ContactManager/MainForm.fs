module MainForm

open System
open System.Drawing
open System.Windows.Forms
open Models

let create () : Form =
    let form = new Form(Text = "Contact Manager", Width = 760, Height = 500)

    let root = new TableLayoutPanel(Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 4)
    root.Padding <- Padding(8)
    root.RowStyles.Add(new RowStyle(SizeType.Absolute, 76.0f)) |> ignore
    root.RowStyles.Add(new RowStyle(SizeType.Absolute, 38.0f)) |> ignore
    root.RowStyles.Add(new RowStyle(SizeType.Percent, 100.0f)) |> ignore
    root.RowStyles.Add(new RowStyle(SizeType.Absolute, 0.0f)) |> ignore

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

    let searchPanel =
        new TableLayoutPanel(Dock = DockStyle.Fill, ColumnCount = 3, RowCount = 1, Padding = Padding(0, 4, 0, 4))

    searchPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 80.0f)) |> ignore
    searchPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 120.0f)) |> ignore
    searchPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100.0f)) |> ignore

    let searchLabel =
        new Label(Text = "Search by", Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft)

    let searchMode = new ComboBox(Dock = DockStyle.Fill, DropDownStyle = ComboBoxStyle.DropDownList)
    searchMode.Items.Add("Name") |> ignore
    searchMode.Items.Add("Phone") |> ignore
    searchMode.SelectedIndex <- 0
    let searchInput = new TextBox(Dock = DockStyle.Fill)

    searchPanel.Controls.Add(searchLabel, 0, 0) |> ignore
    searchPanel.Controls.Add(searchMode, 1, 0) |> ignore
    searchPanel.Controls.Add(searchInput, 2, 0) |> ignore

    let listContainer = new Panel(Dock = DockStyle.Fill)

    let list = new ListView(Dock = DockStyle.Fill, View = View.Details, FullRowSelect = true, MultiSelect = false)
    list.Columns.Add("Name", 220) |> ignore
    list.Columns.Add("Phone", 180) |> ignore
    list.Columns.Add("Email", 280) |> ignore

    let noResultsLabel =
        new Label(
            Text = "No contacts found.",
            Dock = DockStyle.Top,
            Height = 28,
            TextAlign = ContentAlignment.MiddleCenter,
            ForeColor = Color.DimGray,
            Visible = false
        )

    listContainer.Controls.Add(list)
    listContainer.Controls.Add(noResultsLabel)

    let actionPanel =
        new FlowLayoutPanel(Dock = DockStyle.Fill, FlowDirection = FlowDirection.RightToLeft, Padding = Padding(0, 6, 0, 0), Visible = false)

    let deleteButton = new Button(Text = "Delete contact", Width = 120, Height = 30, Visible = false)
    actionPanel.Controls.Add(deleteButton)

    root.Controls.Add(inputPanel, 0, 0) |> ignore
    root.Controls.Add(searchPanel, 0, 1) |> ignore
    root.Controls.Add(listContainer, 0, 2) |> ignore
    root.Controls.Add(actionPanel, 0, 3) |> ignore
    form.Controls.Add(root)

    let book = ref emptyBook

    match Storage.loadContacts() with
    | Ok savedContacts ->
        book.Value <- savedContacts
    | Error error ->
        addButton.Enabled <- false
        searchInput.Enabled <- false
        searchMode.Enabled <- false
        deleteButton.Enabled <- false
        MessageBox.Show(error, "Could not load contacts") |> ignore

    let updateDeleteVisibility () =
        let hasSelection = list.SelectedItems.Count > 0 && deleteButton.Enabled
        deleteButton.Visible <- hasSelection
        actionPanel.Visible <- hasSelection
        root.RowStyles.[3].Height <- if hasSelection then 42.0f else 0.0f

    let displayContacts (contacts: Contact list) =
        list.Items.Clear()

        contacts
        |> List.iter (fun contact ->
            let item = new ListViewItem(contact.Name)
            item.Tag <- contact
            item.SubItems.Add(contact.Phone) |> ignore
            item.SubItems.Add(contact.Email) |> ignore
            list.Items.Add(item) |> ignore)

    let refresh () =
        let matchingContacts =
            if searchMode.SelectedIndex = 1 then
                SearchByPhone.searchByPhone searchInput.Text book.Value
            else
                SearchContact.searchByName searchInput.Text book.Value

        displayContacts matchingContacts
        let hasSearchQuery = not (String.IsNullOrWhiteSpace searchInput.Text)
        noResultsLabel.Visible <- hasSearchQuery && List.isEmpty matchingContacts
        updateDeleteVisibility ()

    searchInput.TextChanged.Add(fun _ -> refresh ())
    searchMode.SelectedIndexChanged.Add(fun _ -> refresh ())

    list.SelectedIndexChanged.Add(fun _ -> updateDeleteVisibility ())

    let tryGetSelectedContact () : Contact option =
        if list.SelectedItems.Count = 0 then
            None
        else
            match list.SelectedItems.[0].Tag with
            | :? Contact as contact -> Some contact
            | _ -> None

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

    deleteButton.Click.Add(fun _ ->
        match tryGetSelectedContact () with
        | None ->
            MessageBox.Show("Please select a contact to delete.", "No contact selected") |> ignore
        | Some contact ->
            let confirmation =
                MessageBox.Show(
                    $"Delete contact \"{contact.Name}\"?",
                    "Confirm delete",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning
                )

            match confirmation with
            | DialogResult.Yes ->
                match DeleteContact.delete contact.Id book.Value with
                | Error error ->
                    MessageBox.Show(error, "Could not delete contact") |> ignore
                | Ok updatedBook ->
                    match Storage.saveContacts updatedBook with
                    | Error error ->
                        MessageBox.Show(error, "Could not save contacts") |> ignore
                    | Ok () ->
                        book.Value <- updatedBook
                        refresh ()
                        MessageBox.Show("Contact deleted successfully.", "Contact deleted") |> ignore
            | _ -> ())

    refresh ()
    form
