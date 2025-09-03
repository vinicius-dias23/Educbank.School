$(function () {

    var productCreateModal = new abp.ModalManager({
        viewUrl: '/Class/ClassModal',
    });

    $('#new-class').click(function () {
        productCreateModal.open();
    });
    productCreateModal.onResult(function(){
        console.log(arguments);
    });

    productCreateModal.onOpen(function () {
        criarEventoSubmitFormClass(productCreateModal);
    });

    productCreateModal.onClose(function () {
    });
    
    
    abp.ajax({
        url: '/api/turmas',
        type: 'GET',
        data: JSON.stringify({}),
        success: function () {
            arguments[0].items.forEach(function (item) {
                var tr = document.createElement('tr');
                var tdNome = document.createElement('td');
                var tdColaboradores = document.createElement('td');
                var tdDisciplinas = document.createElement('td');
                var dropdown = returnDropDownClass(item)
                tdNome.textContent = item['nome'];
                tdColaboradores.textContent = item['colaboradorIds'];
                tdDisciplinas.textContent = item['disciplinaIds'];
                tr.appendChild(tdNome);
                tr.appendChild(tdColaboradores);
                tr.appendChild(tdDisciplinas);
                tr.appendChild(dropdown);
                $('#table-class').append(tr);
            })
        },
        failed: function () {
            abp.notify.success('Falha!');
        }
    });

    
});

function criarEventoSubmitFormClass(modal) {
    $('#class-form').off('submit').on('submit', function (e) {
        e.preventDefault();
        var id = $(e.currentTarget).data('edit-id'); // Se existir, é edição

        var input = {
            nome: $('#Class_Name').val(),
            colaboradorIds: $('#Class_ColaboradoresIds').val(),
            disciplinaIds: $('#Class_DisciplinasIds').val(),
        };
        console.log(input);

        const url = id ? '/api/turmas/' + id : '/api/turmas';
        const method = id ? 'PUT' : 'POST';

        abp.ajax({
            url: url,
            type: method,
            data: JSON.stringify(input),
            success: function () {
                abp.notify.success(id ? 'Turma atualizada com sucesso!' : 'Turma criada com sucesso!');
                abp.event.trigger('class.created');
                setTimeout(function () {
                    modal.close();
                    window.location.reload();
                }, 1000)
            },
            error: function (error) {
                if (error.code !== null) {
                    abp.message.error("Error " + error.code + ": " + error.message);   
                }
                abp.notify.error('Erro ao salvar Turma');
            }
        });
    });
};

function returnDropDownClass(item) {
    var td = document.createElement('td');

    td.innerHTML = `
        <div class="dropdown-class">
            <button class="btn btn-sm btn-light dropdown-toggle" type="button" data-bs-toggle="dropdown" aria-expanded="false">
                ...
            </button>
            <ul class="dropdown-menu">
                <li><a class="dropdown-item edit-button-class" data-id="${item.id}" href="#">Editar</a></li>
                <li><a class="dropdown-item delete-button-class" data-id="${item.id}" href="#">Deletar</a></li>
            </ul>
        </div>
    `;

    return td;
}

$(document).on('click', '.delete-button-class', function (e) {
    e.preventDefault();
    var id = $(e.currentTarget).data('id');

    abp.message.confirm('Tem certeza que deseja deletar este colaborador?', 'Confirmar exclusão', function (confirmed) {
        if (confirmed) {
            abp.ajax({
                url: '/api/turmas/' + id,
                type: 'DELETE',
                success: function () {
                    abp.notify.success('Colaborador deletado com sucesso!');
                    setTimeout(function () {
                        window.location.reload();
                    }, 1000)
                }
            });
        }
    });
});

$(document).on('click', '.edit-button-class', function (e) {
    e.preventDefault();
    var id = $(e.currentTarget).data('id');

    var editModal = new abp.ModalManager({
        viewUrl: '/Class/ClassModal'
    });
    editModal.onOpen(function () {
        abp.ajax({
            url: '/api/turmas/' + id,
            type: 'GET',
            success: function (result) {
                // Preenche os campos
                $('#Class_Name').val(result.nome);
                $('#Class_ColaboradoresIds').val(result.colaboradorIds);
                $('#Class_DisciplinasIds').val(result.disciplinaIds);

                // Armazena o ID no form para usar depois
                $('#class-form').data('edit-id', id);
            }
        });
        criarEventoSubmitFormClass(editModal);
    });
    editModal.open();
});
