// Please see documentation at https://docs.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.

$(document).on('click', '#audit-log button[data-clear]', function () {
    var displayUser = $("#audit-log-filter-form input[name='DisplayUserFields']").val();
    if (displayUser === "true") {
        $("#audit-log-filter-form input[name='TargetUserId']").val("");
        $("#audit-log-filter-form input[name='TargetUserName']").val("");
    }
    $("#audit-log-filter-form input[name='CreatedFrom']").val("");
    $("#audit-log-filter-form input[name='CreatedTo']").val("");
    var page = $("#audit-log .pagination .active").data('page');
    refreshAuditLog(page);
});

$(document).on('submit', '#audit-log-filter-form', function (e) {
    e.preventDefault();

    refreshAuditLog();
});

$(document).on('change', '#audit-log .page-size', function () {
    var pageSize = $(this).val();
    $("#audit-log-filter-form input[name='Size']").val(pageSize);
    refreshAuditLog();
});

$(document).on('click', '#audit-log .page-item', function (e) {
    e.preventDefault();

    var page = $(this).data('page');
    refreshAuditLog(page);
});

function refreshAuditLog(page = 0) {
    $("#audit-log-filter-form input[name='Page']").val(page);

    var form = $('#audit-log-filter-form');

    var data = form.serialize();

    $.ajax({
        url: form.attr('action'),
        type: form.attr('method'),
        data: data,
        success: function (result) {
            $('#audit-log').html(result);
        },
        error: function () {
            alert('Unable to load audit logs.');
        }
    });
}
