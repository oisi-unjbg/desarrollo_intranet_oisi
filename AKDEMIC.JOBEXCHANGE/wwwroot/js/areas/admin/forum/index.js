var forums = (function () {
    var result = {
        ajax: {
            list: {},
            load: {
                create: function (element, event) {
                    var formElements = element.elements;
                    result.ajax.list["forums-ajax-create"] = $.ajax({
                        data: $(element).serialize(),
                        type: element.method,
                        url: element.action,
                        beforeSend: function (jqXHR, settings) {
                            mApp.block($(element).closest(".modal-content"));
                        },
                        complete: function (jqXHR, textStatus) {
                            mApp.unblock($(element).closest(".modal-content"));
                        },
                        error: function (jqXHR, textStatus, errorThrown) {
                            toastr.error(_app.constants.toastr.message.error.create, _app.constants.toastr.title.error);
                        },
                        success: function (data, textStatus, jqXHR) {
                            result.datatable.list["ajax_data"].reload();
                            result.modal.list["forums-modal-create"].modal("hide");
                            toastr.success(_app.constants.toastr.message.success.create, _app.constants.toastr.title.success);
                        }
                    });
                },
                editById: function (element, id ) {

                    //var id = $(element).data("id");
                    $(element).addLoader();
                    result.ajax.list["forums-ajax-edit"] = $.ajax({
                        data: {
                            Id: id
                        },
                        type: 'GET',
                        url: ('/admin/foros/editar/' + id + '').proto().parseURL(),
                        error: function (jqXHR, textStatus, errorThrown) {
                            toastr.error(_app.constants.toastr.message.error.create, _app.constants.toastr.title.error);
                        },
                        success: function (data, textStatus, jqXHR) {
                            //var formElements = $('#forums-modal-edit-form');
                            //console.log(data.canUploadFile);
                            let active = data.active;
                           
                            $("#forums-modal-edit-form input[name='Name']").val(data.name);
                            $("#forums-modal-edit-form textarea[name='Description']").val(data.description);
                            $("#forums-modal-edit-form input[name='Id']").val(data.id);
                            $("#forums-modal-edit-form select[name='Careers']").val(data.careers).trigger("change");
                            $("#Edit_CanUploadFile").prop('checked', data.canUploadFile).change();
                            $("#activeForum option[value='" + active + "']").prop('selected', true);
                            $("#activeForum").trigger("change");
                           
                        },
                        complete: function () {
                            $(element).removeLoader();
                            result.modal.list["forums-modal-edit"] = $("#forums-modal-edit").modal("show");
                        }
                    });
                },
                edit: function (element, event) {
                    var formElements = element.elements;
                    result.ajax.list["forums-ajax-edit"] = $.ajax({
                        data: $(element).serialize(),
                        type: element.method,
                        url: element.action,
                        beforeSend: function (jqXHR, settings) {
                            mApp.block($(element).closest(".modal-content"));
                        },
                        complete: function (jqXHR, textStatus) {
                            mApp.unblock($(element).closest(".modal-content"));
                        },
                        error: function (jqXHR, textStatus, errorThrown) {
                            toastr.error(_app.constants.toastr.message.error.update, _app.constants.toastr.title.error);
                        },
                        success: function (data, textStatus, jqXHR) {

                            result.datatable.list["ajax_data"].reload();
                            result.modal.list["forums-modal-edit"].modal("hide");
                            toastr.success(_app.constants.toastr.message.success.update, _app.constants.toastr.title.success);
                        }
                    });
                }
            }
        },
        datatable: {
            list: {},
            load: {
                get: function () {
                    result.datatable.list["ajax_data"] = $("#ajax_data").mDatatable({
                        data: {
                            source: {
                                read: {
                                    method: "GET",
                                    url: ("/admin/foros/get").proto().parseURL(),
                                },
                            },
                        },
                        columns: [
                            {
                                field: "creationDate",
                                title: "Fecha de creación"
                            },
                            {
                                field: "name",
                                title: "Nombre"
                            },
                            {
                                field: "description",
                                title: "Descripción"
                            },
                            {
                                field: "state",
                                title: "Estado",
                                template: function (row) {
                                    if (row.state) {
                                        return '<span class="m-badge m-badge--success m-badge--wide">Activo</span>';
                                    }
                                    else {
                                        return '<span class="m-badge  m-badge--metal m-badge--wide">Inactivo</span>';
                                    }
                                }
                            },
                            {
                                field: "options",
                                title: "Opciones",
                                sortable: false,
                                filterable: false,
                                template: function (row) {
                                    var template = "";
                                    template += `<button type="button" data-id="' + row.id + '" class="btn btn-info btn-sm m-btn m-btn--icon btn-edit" onClick="forums.edit(this,'${row.id}')"><i class="la la-edit"></i></button>`;
                                    template += " <button class=\"btn btn-danger m-btn btn-sm m-btn--icon\" onclick =\"forums.delete(this, event, '";
                                    template += ("/admin/foros/eliminar/post").proto().parseURL();
                                    template += "', '";
                                    template += row.proto().encode();
                                    template += "')\"><i class=\"la la-trash\"></i></button>";
                                    return template;
                                }
                            }
                        ]
                    });
                }
            }
        },
        select2: {
            init: function () {
                this.careers.init();
            },
            careers: {
                init: function () {
                    $(".select2-careers").prop("disabled", true);
                    $.ajax({
                        url: `/admin/foros/carreras`.proto().parseURL()
                    }).done(function (result) {
                        $(".select2-careers").empty();
                        result.unshift({ id: _app.constants.guid.empty, text: "Todas" });
                        $(".select2-careers").select2({
                            data: result,
                            placeholder: "Carrera"
                        });
                        if (result.length > 1) {
                            $(".select2-careers").prop("disabled", false);
                        }
                        $(".select2-careers").trigger("change");                       
                    });
                }
            }
        },
        modal: {
            list: {},
            load: {
                create: function (element, event) {
                    var forumsModalCreateForm = document.getElementById("forums-modal-create-form");
                    $(".select2-forumactive").select2();
                    _app.modules.form.reset({
                        element: forumsModalCreateForm
                    });

                    $("#Add_Careers").val('').trigger("change");

                    result.modal.list["forums-modal-create"] = $("#forums-modal-create").modal("show");
                },
                edit: function ( element, id) {
                    //var forumsModalEditForm = document.getElementById("forums-modal-edit-form");

                    //_app.modules.form.reset({
                    //    element: forumsModalEditForm
                    //});

                    result.ajax.load.editById(element, id);
        
                }
            }
        },
        swal: {
            list: {},
            load: {
                delete: function (element, event, url, data) {
                    data = data.proto().decode();

                    result.swal.list["forums-swal-delete"] = swal({
                        title: _app.constants.swal.title.delete,
                        type: "warning",
                        showCancelButton: true,
                        showLoaderOnConfirm: true,
                        preConfirm: () => {
                            return new Promise((resolve, reject) => {
                                $.ajax({
                                    data: {
                                        id: data.id
                                    },
                                    type: "POST",
                                    url: url,
                                    beforeSend: function (jqXHR, settings) {

                                    },
                                    complete: function (jqXHR, textStatus) {
                                        resolve();
                                    },
                                    success: function (data, textStatus, jqXHR) {
                                        result.datatable.list["ajax_data"].reload();
                                        toastr.success(_app.constants.toastr.message.success.delete, _app.constants.toastr.title.success);
                                    },
                                    error: function (jqXHR, textStatus, errorThrown) {
                                        toastr.error("La categoría tiene información relacionada", _app.constants.toastr.title.error);
                                    }
                                });
                            });
                        }
                    });
                }
            }
        },
        validate: {
            list: {},
            load: {
                create: function () {
                    result.validate.list["forums-modal-create-form"] = $("#forums-modal-create-form").validate({
                        submitHandler: function (form, event) {
                            event.preventDefault();
                            result.ajax.load.create(form, event);
                        }
                    });
                },
                edit: function () {

                    result.validate.list["forums-modal-edit-form"] = $("#forums-modal-edit-form").validate({
                        submitHandler: function (form, event) {
                            result.ajax.load.edit(form, event);
                        }
                    });
                }
            }
        }
    }
    var switchInput = {
        init: function () {
            this.CanUploadFile.init();
        },
        CanUploadFile: {
            init: function () {
                $("#Edit_CanUploadFile").bootstrapSwitch({
                    onText: 'Si',
                    offText: 'No',
                    onColor: "success",
                    offColor: "danger"
                });

                $("#Add_CanUploadFile").bootstrapSwitch({
                    onText: 'Si',
                    offText: 'No',
                    onColor: "success",
                    offColor: "danger"
                });
            }
        }
    };
    return {
        init: function () {
            $("#activeForum").select2();
            switchInput.init();
            result.datatable.load.get();
            result.validate.load.create();
            result.validate.load.edit();
            result.select2.init();         
        },
        delete: function (element, event, url, data) {
            result.swal.load.delete(element, event, url, data);
        },
        create: function (element, event) {
            result.modal.load.create(element, event);
        },
        edit: function (element, id) {
            result.modal.load.edit(element,id);
        }
    }

}());

$(function () {
    forums.init();
});

