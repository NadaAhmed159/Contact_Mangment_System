module MainForm

open System
open System.Drawing
open System.Windows.Forms
open Models

let create () : Form =
    let accent = Color.FromArgb(37, 99, 235)
    let ink = Color.FromArgb(31, 41, 55)
    let muted = Color.FromArgb(107, 114, 128)
    let canvas = Color.FromArgb(245, 247, 250)

    let form =
        new Form(
            Text = "Contact Manager",
            Width = 1000,
            Height = 680,
            MinimumSize = Size(760, 560),
            StartPosition = FormStartPosition.CenterScreen,
            BackColor = canvas,
            Font = new Font("Segoe UI", 9.0f),
            AutoScaleMode = AutoScaleMode.Font
        )

    let root =
        new TableLayoutPanel(
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 5,
            Padding = Padding(24, 18, 24, 18),
            BackColor = canvas
        )

    root.RowStyles.Add(new RowStyle(SizeType.Absolute, 72.0f)) |> ignore
    root.RowStyles.Add(new RowStyle(SizeType.Absolute, 138.0f)) |> ignore
    root.RowStyles.Add(new RowStyle(SizeType.Absolute, 54.0f)) |> ignore
    root.RowStyles.Add(new RowStyle(SizeType.Percent, 100.0f)) |> ignore
    root.RowStyles.Add(new RowStyle(SizeType.Absolute, 48.0f)) |> ignore

    let header = new TableLayoutPanel(Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1)
    header.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 72.0f)) |> ignore
    header.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 28.0f)) |> ignore

    let headingPanel = new Panel(Dock = DockStyle.Fill)
    let title =
        new Label(
            Text = "Contact Manager",
            AutoSize = true,
            Location = Point(0, 0),
            Font = new Font("Segoe UI", 21.0f, FontStyle.Bold),
            ForeColor = ink
        )

    let subtitle =
        new Label(
            Text = "Keep your people and their details in one place.",
            AutoSize = true,
            Location = Point(2, 42),
            Font = new Font("Segoe UI", 9.0f),
            ForeColor = muted
        )

    headingPanel.Controls.Add(title)
    headingPanel.Controls.Add(subtitle)

    let contactCountLabel =
        new Label(
            Text = "0 CONTACTS",
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleRight,
            Font = new Font("Segoe UI", 9.0f, FontStyle.Bold),
            ForeColor = accent
        )

    header.Controls.Add(headingPanel, 0, 0) |> ignore
    header.Controls.Add(contactCountLabel, 1, 0) |> ignore

    let addCard =
        new TableLayoutPanel(
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 2,
            Padding = Padding(16, 10, 16, 12),
            BackColor = Color.White
        )

    addCard.RowStyles.Add(new RowStyle(SizeType.Absolute, 30.0f)) |> ignore
    addCard.RowStyles.Add(new RowStyle(SizeType.Percent, 100.0f)) |> ignore

    let addTitle =
        new Label(
            Text = "Add a contact",
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft,
            Font = new Font("Segoe UI", 11.0f, FontStyle.Bold),
            ForeColor = ink
        )

    let inputPanel =
        new TableLayoutPanel(Dock = DockStyle.Fill, ColumnCount = 4, RowCount = 2)

    [ 26.0f; 26.0f; 28.0f; 20.0f ]
    |> List.iter (fun width -> inputPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, width)) |> ignore)

    inputPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 23.0f)) |> ignore
    inputPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100.0f)) |> ignore

    let makeLabel text =
        new Label(
            Text = text,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.BottomLeft,
            ForeColor = muted,
            Margin = Padding(4, 0, 8, 2)
        )

    let makeTextBox () =
        new TextBox(
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 10.0f),
            Margin = Padding(4, 4, 10, 2)
        )

    let nameInput = makeTextBox ()
    let phoneInput = makeTextBox ()
    let emailInput = makeTextBox ()
    let addButton =
        new Button(
            Text = "Add contact",
            Dock = DockStyle.Fill,
            BackColor = accent,
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 9.0f, FontStyle.Bold),
            Margin = Padding(4, 4, 0, 2),
            Cursor = Cursors.Hand
        )

    addButton.FlatAppearance.BorderSize <- 0

    inputPanel.Controls.Add(makeLabel "Name", 0, 0) |> ignore
    inputPanel.Controls.Add(makeLabel "Phone", 1, 0) |> ignore
    inputPanel.Controls.Add(makeLabel "Email (optional)", 2, 0) |> ignore
    inputPanel.Controls.Add(nameInput, 0, 1) |> ignore
    inputPanel.Controls.Add(phoneInput, 1, 1) |> ignore
    inputPanel.Controls.Add(emailInput, 2, 1) |> ignore
    inputPanel.Controls.Add(addButton, 3, 1) |> ignore
    addCard.Controls.Add(addTitle, 0, 0) |> ignore
    addCard.Controls.Add(inputPanel, 0, 1) |> ignore

    let searchPanel =
        new TableLayoutPanel(
            Dock = DockStyle.Fill,
            ColumnCount = 4,
            RowCount = 1,
            Padding = Padding(0, 7, 0, 7)
        )

    searchPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 105.0f)) |> ignore
    searchPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 125.0f)) |> ignore
    searchPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100.0f)) |> ignore
    searchPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 82.0f)) |> ignore

    let searchLabel =
        new Label(
            Text = "Find contacts",
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft,
            Font = new Font("Segoe UI", 9.0f, FontStyle.Bold),
            ForeColor = ink
        )

    let searchMode =
        new ComboBox(Dock = DockStyle.Fill, DropDownStyle = ComboBoxStyle.DropDownList, Margin = Padding(3, 2, 8, 2))

    searchMode.Items.Add("Name") |> ignore
    searchMode.Items.Add("Phone") |> ignore
    searchMode.SelectedIndex <- 0

    let searchInput =
        new TextBox(
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 10.0f),
            Margin = Padding(3, 2, 8, 2)
        )

    let clearButton =
        new Button(
            Text = "Clear",
            Dock = DockStyle.Fill,
            BackColor = Color.White,
            ForeColor = ink,
            FlatStyle = FlatStyle.Flat,
            Margin = Padding(2),
            Cursor = Cursors.Hand
        )

    clearButton.FlatAppearance.BorderColor <- Color.FromArgb(209, 213, 219)
    searchPanel.Controls.Add(searchLabel, 0, 0) |> ignore
    searchPanel.Controls.Add(searchMode, 1, 0) |> ignore
    searchPanel.Controls.Add(searchInput, 2, 0) |> ignore
    searchPanel.Controls.Add(clearButton, 3, 0) |> ignore

    let listContainer = new Panel(Dock = DockStyle.Fill, BackColor = Color.White, Padding = Padding(1))

    let list =
        new ListView(
            Dock = DockStyle.Fill,
            View = View.Details,
            FullRowSelect = true,
            MultiSelect = false,
            GridLines = true,
            BorderStyle = BorderStyle.None,
            BackColor = Color.White,
            ForeColor = ink,
            Font = new Font("Segoe UI", 9.5f),
            HideSelection = false
        )

    list.Columns.Add("Name", 280) |> ignore
    list.Columns.Add("Phone", 210) |> ignore
    list.Columns.Add("Email", 390) |> ignore

    let noResultsLabel =
        new Label(
            Text = "No contacts yet. Add your first contact above.",
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleCenter,
            ForeColor = muted,
            Font = new Font("Segoe UI", 10.0f),
            Visible = false
        )

    listContainer.Controls.Add(list)
    listContainer.Controls.Add(noResultsLabel)

    let footer = new TableLayoutPanel(Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1)
    footer.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100.0f)) |> ignore
    footer.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 230.0f)) |> ignore

    let statusLabel =
        new Label(
            Text = "Ready",
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft,
            ForeColor = muted
        )

    let actionPanel =
        new FlowLayoutPanel(
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.RightToLeft,
            WrapContents = false,
            Padding = Padding(0, 5, 0, 0)
        )

    let deleteButton =
        new Button(
            Text = "Delete",
            Width = 88,
            Height = 32,
            Visible = false,
            BackColor = Color.White,
            ForeColor = Color.FromArgb(185, 28, 28),
            FlatStyle = FlatStyle.Flat,
            Cursor = Cursors.Hand
        )

    let editButton =
        new Button(
            Text = "Edit",
            Width = 78,
            Height = 32,
            Visible = false,
            BackColor = Color.White,
            ForeColor = ink,
            FlatStyle = FlatStyle.Flat,
            Cursor = Cursors.Hand
        )

    deleteButton.FlatAppearance.BorderColor <- Color.FromArgb(252, 165, 165)
    editButton.FlatAppearance.BorderColor <- Color.FromArgb(209, 213, 219)
    actionPanel.Controls.Add(deleteButton)
    actionPanel.Controls.Add(editButton)
    footer.Controls.Add(statusLabel, 0, 0) |> ignore
    footer.Controls.Add(actionPanel, 1, 0) |> ignore

    root.Controls.Add(header, 0, 0) |> ignore
    root.Controls.Add(addCard, 0, 1) |> ignore
    root.Controls.Add(searchPanel, 0, 2) |> ignore
    root.Controls.Add(listContainer, 0, 3) |> ignore
    root.Controls.Add(footer, 0, 4) |> ignore
    form.Controls.Add(root)

    let book = ref emptyBook

    match Storage.loadContacts() with
    | Ok savedContacts ->
        book.Value <- savedContacts
    | Error error ->
        addButton.Enabled <- false
        searchInput.Enabled <- false
        searchMode.Enabled <- false
        clearButton.Enabled <- false
        deleteButton.Enabled <- false
        editButton.Enabled <- false
        MessageBox.Show(error, "Could not load contacts") |> ignore

    let updateActionVisibility () =
        let hasSelection = list.SelectedItems.Count > 0 && deleteButton.Enabled
        deleteButton.Visible <- hasSelection
        editButton.Visible <- hasSelection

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
        noResultsLabel.Text <-
            if hasSearchQuery then "No contacts match your search."
            else "No contacts yet. Add your first contact above."
        noResultsLabel.Visible <- List.isEmpty matchingContacts
        contactCountLabel.Text <- $"{Map.count book.Value} CONTACTS"
        statusLabel.Text <- $"{Map.count book.Value} contacts"
        updateActionVisibility ()

    let tryGetSelectedContact () : Contact option =
        if list.SelectedItems.Count = 0 then
            None
        else
            match list.SelectedItems.[0].Tag with
            | :? Contact as contact -> Some contact
            | _ -> None

    let resizeListColumns () =
        let availableWidth = max 300 (list.ClientSize.Width - SystemInformation.VerticalScrollBarWidth - 4)
        let nameWidth = int (float availableWidth * 0.34)
        let phoneWidth = int (float availableWidth * 0.26)
        list.Columns.[0].Width <- nameWidth
        list.Columns.[1].Width <- phoneWidth
        list.Columns.[2].Width <- availableWidth - nameWidth - phoneWidth

    let showEditDialog (contact: Contact) =
        let dialog =
            new Form(
                Text = "Edit contact",
                Width = 460,
                Height = 290,
                MinimumSize = Size(460, 290),
                MaximumSize = Size(460, 290),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false,
                BackColor = canvas,
                Font = new Font("Segoe UI", 9.0f),
                AutoScaleMode = AutoScaleMode.Font
            )

        let dialogLayout =
            new TableLayoutPanel(
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 4,
                Padding = Padding(20),
                BackColor = canvas
            )

        dialogLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 90.0f)) |> ignore
        dialogLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100.0f)) |> ignore
        dialogLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 33.0f)) |> ignore
        dialogLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 33.0f)) |> ignore
        dialogLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 34.0f)) |> ignore
        dialogLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 48.0f)) |> ignore

        let editName = makeTextBox ()
        let editPhone = makeTextBox ()
        let editEmail = makeTextBox ()
        editName.Text <- contact.Name
        editPhone.Text <- contact.Phone
        editEmail.Text <- contact.Email

        let addDialogField (row: int) (label: string) (input: TextBox) =
            let fieldLabel =
                new Label(
                    Text = label,
                    Dock = DockStyle.Fill,
                    TextAlign = ContentAlignment.MiddleLeft,
                    ForeColor = muted
                )

            input.Margin <- Padding(3, 7, 3, 3)
            dialogLayout.Controls.Add(fieldLabel, 0, row) |> ignore
            dialogLayout.Controls.Add(input, 1, row) |> ignore

        addDialogField 0 "Name" editName
        addDialogField 1 "Phone" editPhone
        addDialogField 2 "Email" editEmail

        let dialogActions =
            new FlowLayoutPanel(
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.RightToLeft,
                WrapContents = false
            )

        let saveButton =
            new Button(
                Text = "Save changes",
                Width = 112,
                Height = 32,
                BackColor = accent,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9.0f, FontStyle.Bold),
                Cursor = Cursors.Hand
            )

        let cancelButton =
            new Button(
                Text = "Cancel",
                Width = 82,
                Height = 32,
                BackColor = Color.White,
                ForeColor = ink,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            )

        saveButton.FlatAppearance.BorderSize <- 0
        cancelButton.FlatAppearance.BorderColor <- Color.FromArgb(209, 213, 219)
        cancelButton.DialogResult <- DialogResult.Cancel
        dialogActions.Controls.Add(saveButton)
        dialogActions.Controls.Add(cancelButton)
        dialogLayout.Controls.Add(dialogActions, 0, 3)
        dialogLayout.SetColumnSpan(dialogActions, 2)
        dialog.Controls.Add(dialogLayout)
        dialog.AcceptButton <- saveButton
        dialog.CancelButton <- cancelButton

        saveButton.Click.Add(fun _ ->
            match EditContact.editContact book.Value contact.Id editName.Text editPhone.Text editEmail.Text with
            | Error error ->
                MessageBox.Show(error, "Could not edit contact") |> ignore
            | Ok updatedBook ->
                match Storage.saveContacts updatedBook with
                | Error error ->
                    MessageBox.Show(error, "Could not save contacts") |> ignore
                | Ok () ->
                    book.Value <- updatedBook
                    dialog.DialogResult <- DialogResult.OK)

        dialog.ShowDialog(form)

    searchInput.TextChanged.Add(fun _ -> refresh ())
    searchMode.SelectedIndexChanged.Add(fun _ -> refresh ())
    list.SelectedIndexChanged.Add(fun _ -> updateActionVisibility ())
    list.Resize.Add(fun _ -> resizeListColumns ())
    clearButton.Click.Add(fun _ -> searchInput.Clear())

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
                statusLabel.Text <- "Contact added successfully.")

    editButton.Click.Add(fun _ ->
        match tryGetSelectedContact () with
        | None -> ()
        | Some contact ->
            if showEditDialog contact = DialogResult.OK then
                refresh ()
                statusLabel.Text <- "Contact updated successfully.")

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
                        statusLabel.Text <- "Contact deleted successfully."
            | _ -> ())

    refresh ()
    form
