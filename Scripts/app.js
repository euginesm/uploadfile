$(function () {
    var $county = $('#countySelect');
    var $city = $('#citySelect');
    var $fileInput = $('#fileInput');
    var $uploadBtn = $('#uploadBtn');
    var $status = $('#statusMessage');

    // Cascading dropdown: County -> City
    $county.on('change', function () {
        var countyId = $(this).val();
        $city.html('<option value="">-- Select City --</option>');
        $city.prop('disabled', true);
        updateUploadButton();

        if (!countyId) return;

        $.getJSON('/Home/GetCities', { countyId: countyId }, function (cities) {
            $.each(cities, function (i, city) {
                $city.append('<option value="' + city.Id + '">' + city.Name + '</option>');
            });
            $city.prop('disabled', false);
        });
    });

    // Enable Upload button when all fields are filled
    $city.on('change', updateUploadButton);
    $fileInput.on('change', updateUploadButton);

    function updateUploadButton() {
        var hasCounty = $county.val() !== '' && $county.val() !== null;
        var hasCity = $city.val() !== '' && $city.val() !== null;
        var hasFile = $fileInput.val() !== '';
        $uploadBtn.prop('disabled', !(hasCounty && hasCity && hasFile));
    }

    // Upload file via AJAX
    $uploadBtn.on('click', function () {
        var formData = new FormData();
        formData.append('file', $fileInput[0].files[0]);
        formData.append('countyId', $county.val());
        formData.append('cityId', $city.val());

        $uploadBtn.prop('disabled', true).text('Uploading...');
        $status.text('').removeClass('success error');

        $.ajax({
            url: '/Home/Upload',
            type: 'POST',
            data: formData,
            processData: false,
            contentType: false,
            success: function (response) {
                if (response.success) {
                    $status.text(response.message).addClass('success');
                    addFileRow(response.fileInfo);
                    // Reset form
                    $fileInput.val('');
                    updateUploadButton();
                } else {
                    $status.text(response.message).addClass('error');
                }
            },
            error: function () {
                $status.text('An error occurred during upload.').addClass('error');
            },
            complete: function () {
                $uploadBtn.text('Upload');
                updateUploadButton();
            }
        });
    });

    function addFileRow(file) {
        $('#noFilesMessage').hide();
        var row = '<tr>' +
            '<td>' + escapeHtml(file.FileName) + '</td>' +
            '<td>' + formatFileSize(file.FileSize) + '</td>' +
            '<td>' + escapeHtml(file.County) + '</td>' +
            '<td>' + escapeHtml(file.City) + '</td>' +
            '<td>' + escapeHtml(file.UploadDate) + '</td>' +
            '</tr>';
        $('#filesTable tbody').append(row);
    }

    function formatFileSize(bytes) {
        if (bytes < 1024) return bytes + ' B';
        if (bytes < 1024 * 1024) return (bytes / 1024).toFixed(1) + ' KB';
        return (bytes / (1024 * 1024)).toFixed(1) + ' MB';
    }

    function escapeHtml(text) {
        var div = document.createElement('div');
        div.appendChild(document.createTextNode(text));
        return div.innerHTML;
    }
});
