$(function () {

    var productCreateModal = new abp.ModalManager({
        viewUrl: '/Subject/SubjectModal',
    });

    $('#new-subject').click(function () {
        productCreateModal.open();
    });
    productCreateModal.onResult(function(){
        console.log(arguments);
    });

    productCreateModal.onOpen(function () {
        criarEventoSubmitFormSubject(productCreateModal);
    });

    productCreateModal.onClose(function () {
    });


    abp.ajax({
        url: '/api/disciplinas',
        type: 'GET',
        data: JSON.stringify({}),
        success: function () {
            arguments[0].items.forEach(function (item) {
                var tr = document.createElement('tr');
                var tdNome = document.createElement('td');
                var tdDescricao = document.createElement('td');
                var dropdown = returnDropDownSubject(item)
                tdNome.textContent = item['nome'];
                tdDescricao.textContent = item['descricao'];
                tr.appendChild(tdNome);
                tr.appendChild(tdDescricao);
                tr.appendChild(dropdown);
                $('#table-subject').append(tr);
            })
        },
        failed: function () {
            abp.notify.success('Falha!');
        }
    });

    /*  */
});

function criarEventoSubmitFormSubject(modal) {
    $('#subject-form').off('submit').on('submit', function (e) {
        e.preventDefault();
        var id = $(e.currentTarget).data('edit-id'); // Se existir, é edição

        var input = {
            nome: $('#Subject_Name').val(),
            descricao: $('#Subject_Descricao').val(),
        };
        console.log(input);

        const url = id ? '/api/disciplinas/' + id : '/api/disciplinas';
        const method = id ? 'PUT' : 'POST';

        abp.ajax({
            url: url,
            type: method,
            data: JSON.stringify(input),
            success: function () {
                abp.notify.success(id ? 'Disciplina atualizada com sucesso!' : 'Disciplina criado com sucesso!');
                abp.event.trigger('subject.created');
                setTimeout(function () {
                    modal.close();
                    window.location.reload();
                }, 1000)
            },
            error: function () {
                abp.notify.error('Erro ao salvar disciplina');
            }
        });
    });
};

function returnDropDownSubject(item) {
    var td = document.createElement('td');

    td.innerHTML = `
        <div class="dropdown">
            <button class="btn btn-sm btn-light dropdown-toggle" type="button" data-bs-toggle="dropdown" aria-expanded="false">
                ...
            </button>
            <ul class="dropdown-menu">
                <li><a class="dropdown-item edit-button-subject" data-id="${item.id}" href="#">Editar</a></li>
                <li><a class="dropdown-item delete-button-subject" data-id="${item.id}" href="#">Deletar</a></li>
            </ul>
        </div>
    `;

    return td;
}

$(document).on('click', '.delete-button-subject', function (e) {
    e.preventDefault();
    var id = $(e.currentTarget).data('id');

    abp.message.confirm('Tem certeza que deseja deletar esta disciplina?', 'Confirmar exclusão', function (confirmed) {
        if (confirmed) {
            abp.ajax({
                url: '/api/disciplinas/' + id,
                type: 'DELETE',
                success: function () {
                    abp.notify.success('Disciplina deletada com sucesso!');
                    setTimeout(function () {
                        window.location.reload();
                    }, 1000)
                }
            });
        }
    });
});

$(document).on('click', '.edit-button-subject', function (e) {
    e.preventDefault();
    var id = $(e.currentTarget).data('id');

    var editModal = new abp.ModalManager({
        viewUrl: '/Subject/SubjectModal'
    });
    editModal.onOpen(function () {
        abp.ajax({
            url: '/api/disciplinas/' + id,
            type: 'GET',
            success: function (result) {
                // Preenche os campos
                $('#Subject_Name').val(result.nome);
                $('#Subject_Descricao').val(result.descricao);

                // Armazena o ID no form para usar depois
                $('#subject-form').data('edit-id', id);
            }
        });
        criarEventoSubmitFormSubject(editModal);
    });
    editModal.open();
});
