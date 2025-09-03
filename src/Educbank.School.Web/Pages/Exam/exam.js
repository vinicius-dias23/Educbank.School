$(function () {
    $('#uploadForm').submit(function (e) {
        e.preventDefault();
        const fd = new FormData();
        fd.append('file', $('#fileInput')[0].files[0]);

        abp.ajax({
            url: '/api/provas/files',
            type: 'POST',
            data: fd,
            processData: false,
            contentType: false
        }).done(() => {
            abp.notify.success('Arquivo enviado com sucesso!');
            $('#fileInput').val('');
        });
    });
});