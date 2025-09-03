$(function () {

    var productCreateModal = new abp.ModalManager({
        viewUrl: '/Employee/EmployeeModal',
    });

    $('#teste').click(function () {
        productCreateModal.open();
    });
    productCreateModal.onResult(function(){
        console.log(arguments);
    });

    productCreateModal.onOpen(function () {
        criarEventoSubmitForm(productCreateModal);
    });

    productCreateModal.onClose(function () {
    });
    
    
    abp.ajax({
        url: '/api/colaboradores',
        type: 'GET',
        data: JSON.stringify({}),
        success: function () {
            arguments[0].items.forEach(function (item) {
                var tr = document.createElement('tr');
                var tdNomeCompleto = document.createElement('td');
                var tdNCpf = document.createElement('td');
                var tdDataNascimento = document.createElement('td');
                var tdDataInicio = document.createElement('td');
                var tdCargo = document.createElement('td');
                var dropdown = returnDropDown(item)
                tdNomeCompleto.textContent = item['nomeCompleto'];
                tdNCpf.textContent = item['cpf'];
                tdDataNascimento.textContent = item['dataNascimento'];
                tdDataInicio.textContent = item['dataInicio'];
                tdCargo.textContent = item['cargo'];
                tr.appendChild(tdNomeCompleto);
                tr.appendChild(tdNCpf);
                tr.appendChild(tdDataNascimento);
                tr.appendChild(tdDataInicio);
                tr.appendChild(tdCargo);
                tr.appendChild(dropdown);
                $('#table').append(tr);
            })
        },
        failed: function () {
            abp.notify.success('Falha!');
        }
    });

    
});

function criarEventoSubmitForm(modal) {
    $('#employee-form').off('submit').on('submit', function (e) {
        e.preventDefault();
        var id = $(e.currentTarget).data('edit-id'); // Se existir, é edição

        var input = {
            nomeCompleto: $('#Employee_Name').val(),
            cpf: $('#Employee_Cpf').val(),
            dataNascimento: $('#Employee_DateBirth').val(),
            dataInicio: $('#Employee_ReleaseDate').val(),
            cargo: $('#Employee_Position').val()
        };
        console.log(input);

        const url = id ? '/api/colaboradores/' + id : '/api/colaboradores';
        const method = id ? 'PUT' : 'POST';

        abp.ajax({
            url: url,
            type: method,
            data: JSON.stringify(input),
            success: function () {
                abp.notify.success(id ? 'Colaborador atualizado com sucesso!' : 'Colaborador criado com sucesso!');
                abp.event.trigger('employee.created');
                setTimeout(function () {
                    modal.close();
                    window.location.reload();
                }, 1000)
            },
            error: function () {
                abp.notify.error('Erro ao salvar colaborador');
            }
        });
    });
};

function returnDropDown(item) {
    var td = document.createElement('td');

    td.innerHTML = `
        <div class="dropdown-employee">
            <button class="btn btn-sm btn-light dropdown-toggle" type="button" data-bs-toggle="dropdown" aria-expanded="false">
                ...
            </button>
            <ul class="dropdown-menu">
                <li><a class="dropdown-item edit-button-employee" data-id="${item.id}" href="#">Editar</a></li>
                <li><a class="dropdown-item delete-button-employee" data-id="${item.id}" href="#">Deletar</a></li>
            </ul>
        </div>
    `;

    return td;
}

$(document).on('click', '.delete-button-employee', function (e) {
    e.preventDefault();
    var id = $(e.currentTarget).data('id');

    abp.message.confirm('Tem certeza que deseja deletar este colaborador?', 'Confirmar exclusão', function (confirmed) {
        if (confirmed) {
            abp.ajax({
                url: '/api/colaboradores/' + id,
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

$(document).on('click', '.edit-button-employee', function (e) {
    e.preventDefault();
    var id = $(e.currentTarget).data('id');

    var editModal = new abp.ModalManager({
        viewUrl: '/Employee/EmployeeModal'
    });
    editModal.onOpen(function () {
        abp.ajax({
            url: '/api/colaboradores/' + id,
            type: 'GET',
            success: function (result) {
                // Preenche os campos
                $('#Employee_Name').val(result.nomeCompleto);
                $('#Employee_Cpf').val(result.cpf);
                $('#Employee_DateBirth').val(result.dataNascimento?.substring(0, 10));
                $('#Employee_ReleaseDate').val(result.dataInicio?.substring(0, 10));
                $('#Employee_Position').val(result.cargo);

                // Armazena o ID no form para usar depois
                $('#employee-form').data('edit-id', id);
            }
        });
        criarEventoSubmitForm(editModal);
    });
    editModal.open();
});
