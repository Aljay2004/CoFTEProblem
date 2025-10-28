Imports Microsoft.VisualBasic.Devices

Public Class Form1
    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click

    Public Class CoFTEProblem
        Public Property Title As String
        Public Property Artist As String
        Public Property Category As String
        Public Property Price As Decimal
    End Class

    ' Collection of artworks
    Private artworks As New List(Of Artwork)

    ' Add Artwork Button
    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        Try
            ' Validation
            If txtTitle.Text.Trim() = "" OrElse txtArtist.Text.Trim() = "" OrElse txtPrice.Text.Trim() = "" OrElse cboCategory.SelectedIndex = -1 Then
                MessageBox.Show("Please fill in all fields.", "Missing Information", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Sub
            End If

            Dim price As Decimal
            If Not Decimal.TryParse(txtPrice.Text, price) Then
                MessageBox.Show("Invalid price. Please enter a numeric value.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Exit Sub
            End If

            ' Create artwork record
            Dim art As New Artwork With {
                .Title = txtTitle.Text,
                .Artist = txtArtist.Text,
                .Category = cboCategory.SelectedItem.ToString(),
                .price = price
            }

            artworks.Add(art)
            UpdateGrid()

            ' Clear inputs
            txtTitle.Clear()
            txtArtist.Clear()
            txtPrice.Clear()
            cboCategory.SelectedIndex = -1
            txtTitle.Focus()

        Catch ex As Exception
            MessageBox.Show("An error occurred: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' Display artworks in DataGridView
    Private Sub UpdateGrid()
        dgvArtworks.DataSource = Nothing
        dgvArtworks.DataSource = artworks
        dgvArtworks.Columns("Title").HeaderText = "Artwork Title"
        dgvArtworks.Columns("Artist").HeaderText = "Artist"
        dgvArtworks.Columns("Category").HeaderText = "Category"
        dgvArtworks.Columns("Price").HeaderText = "Price (PHP)"
    End Sub

    ' Analyze Exhibit Button
    Private Sub btnAnalyze_Click(sender As Object, e As EventArgs) Handles btnAnalyze.Click
        If artworks.Count = 0 Then
            MessageBox.Show("No artworks to analyze.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If

        ' Using LINQ for analysis
        Dim totalArtworks = artworks.Count
        Dim averagePrice = artworks.Average(Function(a) a.Price)
        Dim highest = artworks.OrderByDescending(Function(a) a.Price).First()
        Dim lowest = artworks.OrderBy(Function(a) a.Price).First()

        ' Count by category
        Dim categoryCount = artworks.GroupBy(Function(a) a.Category).Select(Function(g) g.Key & " - " & g.Count()).ToList()

        ' Display results
        lblTotal.Text = $"Total Artworks: {totalArtworks}"
        lblAverage.Text = $"Average Price: P{averagePrice:N2}"
        lblHighest.Text = $"Highest Priced Artwork: ""{highest.Title}"" by {highest.Artist}"
        lblLowest.Text = $"Lowest Priced Artwork: ""{lowest.Title}"" by {lowest.Artist}"
        lblCategoryBreakdown.Text = "Category Breakdown: " & String.Join(", ", categoryCount)
    End Sub

    ' Clear Data Button
    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        artworks.Clear()
        dgvArtworks.DataSource = Nothing
        lblTotal.Text = "Total Artworks:"
        lblAverage.Text = "Average Price:"
        lblHighest.Text = "Highest Priced Artwork:"
        lblLowest.Text = "Lowest Priced Artwork:"
        lblCategoryBreakdown.Text = "Category Breakdown:"
    End Sub

End Class
