var InitApp = function () {
    var table = {
        object: null,
        options: {
            ajax: {
                url: "/admin/ficha-evaluacion/get".proto().parseURL(),
                type: "GET",
                data: function (data) {
                    delete data.columns;
                    data.search = $("#search").val();            
                }
            },
            columns: [
                {
                    data: "name",
                    title: "Nombre"
                },
                {
                    data: null,
                    title: "Estado",
                    render: function (data) {
                        var status = {
                            "true": { title: "Activo", class: " m-badge--success" },
                            "false": { title: "Inactivo", class: " m-badge--danger" }
                        };
                        return `<span class="m-badge ${status[data.isActive].class} m-badge--wide">${status[data.isActive].title
                            }</span>`;
                    }
                },
                {
                    data: null,
                    title: "Opciones",
                    orderable: false,
                    render: function (data) {
                        var template = "";
                        var editUrl = `/admin/ficha-evaluacion/editar/${data.id}`.proto().parseURL();
                        template = `<a class="btn btn-primary btn-sm m-btn" href="${editUrl}"><i class=\"la la-pencil\"></i></a> `;
                        template += `<button class="btn btn-metal btn-sm m-btn btn-check" data-id='${data.id}' ><i class=\"la la-check-square\"></i></button> `;
                        template += `<button class="btn btn-info btn-sm m-btn btn-eye" data-id='${data.id}'><i class=\"la la-eye\"></i></button>`;

                        return template;
                    }
                }
            ]
        },
        reload: function () {
            this.object.ajax.reload();
        },
        init: function () {
            this.object = $("#data-table").DataTable(this.options);
            $("#data-table").on('click', '.btn-eye', function () {
                var id = $(this).data('id');
                window.location.href = `/admin/ficha-evaluacion/${id}/listados-de-estudiantes`
            });

            $("#data-table").on('click', '.btn-check', function () {
                var id = $(this).data('id');
                window.location.href = `/admin/ficha-evaluacion/${id}/calificacion-estudiantes`
            });
            $("#search").doneTyping(function () {
                table.reload();
            });
        },
    };
    var modal = {
        formobject: $("#record-modal-create-form"),
        init: function () {
            this.formobject.validate({
                rules: {
                    Name: {
                        required: true,
                        maxlength: 200
                    },
                },
                submitHandler: function (e) {

                    mApp.block(".modal-content");
                    $.ajax({
                        url: "/admin/ficha-evaluacion/crear/post",//$(e).attr("action"),
                        type: "POST",
                        data: $(e).serialize()
                    })
                        .done(function (data) {
                            toastr.success(_app.constants.toastr.message.success.create, _app.constants.toastr.title.success);
                            window.location.href = "/admin/ficha-evaluacion/editar/" + data;
                        })
                        .fail(function () {
                            toastr.error(_app.constants.toastr.message.error.create, _app.constants.toastr.title.error);
                        })
                        .always(function () {
                            mApp.unblock(".modal-content");
                        });
                }
            });
        }
    };
    var select = function () {
        $.ajax({
            type: 'GET',
            url: '/admin/ficha-evaluacion/nivel-de-categorias',
            success: function (data) {
                $("#CategorizationLevelHeaderId").select2({
                    data: data
                });
            }
        });       
    
    };

    return {
        init: function () {
            table.init();
            modal.init();
            select();
        }
    };
}();

$(function () {
    InitApp.init();
});