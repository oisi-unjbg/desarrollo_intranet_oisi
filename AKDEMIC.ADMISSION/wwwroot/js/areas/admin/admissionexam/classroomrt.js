var InitApp = function () {
    var datatable = {
        classroom: {
            object: null,
            options: {
                serverSide: false,
                filter: false,
                lengthChange: false,
                pageLength: 20,
                paging: true,
                ajax: {
                    url: `/admin/examen-admision/asignacion/${$("#Id").val()}/aulas/get`.proto().parseURL(),
                    type: "GET"
                },
                columns: [
                    {
                        title: "Aula",
                        data: "classroom"
                    },
                    {
                        title: "Sede",
                        data: "campus"
                    },
                    {
                        title: "Capacidad",
                        data: "capacity"
                    },
                    {
                        title: "Opciones",
                        data: null,
                        orderable: false,
                        render: function (data) {
                            return `<button data-object="${data.proto().encode()}" class="btn btn-info btn-sm m-btn m-btn--icon edit"><span><i class="la la-edit"></i><span> Editar </span></span></button>` +
                                ` <button class="btn btn-danger m-btn btn-sm m-btn--icon m-btn--icon-only delete" data-id="${data.id}"><i class="la la-trash"></i></button>`;
                        }
                    }
                ]
            },
            init: function () {
                datatable.classroom.object = $("#classroom_table").DataTable(datatable.classroom.options);

                $("#classroom_table")
                    .on("click", ".delete", function () {
                        form.delete.confirmation($(this).data("id"));
                    })
                    .on("click", ".edit", function () {
                        var classroom = $(this).data("object").proto().decode();

                        form.edit.load(classroom.id, classroom.classroomId, classroom.classroom, classroom.capacity, classroom.teachers, classroom.careers);
                    });
            },
            reload: function () {
                datatable.classroom.object.ajax.reload();
            }
        },
        postulant: {
            object: null,
            options: {
                serverSide: false,
                filter: false,
                lengthChange: false,
                pageLength: 50,
                ajax: {
                    url: `/admin/examen-admision/asignacion/${$("#Id").val()}/postulantes/get`.proto().parseURL(),
                    type: "GET"
                },
                columns: [
                    {
                        title: "Documento",
                        data: "document"
                    },
                    {
                        title: "Postulante",
                        data: "postulant"
                    },
                    {
                        title: "Aula asignada",
                        data: "classroom"
                    },
                    {
                        title: "Campus",
                        data: "campus"
                    }
                ]
            },
            init: function () {
                datatable.postulant.object = $("#postulant_table").DataTable(datatable.postulant.options);
            },
            reload: function () {
                datatable.postulant.object.ajax.reload();
            }
        },
        careers: {
            object: null,
            objectedit: null,
            objectBuilding: null,
            options: getClientSideDataTableConfiguration(),
            init: function () {
                datatable.careers.object = $("#careers_table").DataTable(datatable.careers.options);

                $("#careers_table").on("click", ".career-delete", function (e) {
                    datatable.careers.object
                        .row($(this).parents('tr'))
                        .remove()
                        .draw();
                });
            },
            initedit: function () {
                datatable.careers.objectedit = $("#careers_edit_table").DataTable(datatable.careers.options);

                $("#careers_edit_table").on("click", ".career-delete", function (e) {
                    datatable.careers.objectedit
                        .row($(this).parents('tr'))
                        .remove()
                        .draw();
                });
            },
            initBuilding: function () {
                datatable.careers.objectBuilding = $("#bcareers-table").DataTable(datatable.careers.options);

                $("#bcareers-table").on("click", ".career-delete", function (e) {
                    datatable.careers.objectBuilding
                        .row($(this).parents('tr'))
                        .remove()
                        .draw();
                });
            },
            reload: function () {
                datatable.careers.object.ajax.reload();
            }
        },
        teacher: {
            object: null,
            options: {
                serverSide: false,
                filter: false,
                lengthChange: false,
                pageLength: 50,
                ajax: {
                    url: `/admin/examen-admision/asignacion/${$("#Id").val()}/docentes/get`.proto().parseURL(),
                    type: "GET"
                },
                columns: [
                    {
                        title: "Usuario",
                        data: "user"
                    },
                    {
                        title: "Nombre",
                        data: "name"
                    },
                    {
                        title: "Aula asignada",
                        data: "classroom"
                    },
                    {
                        title: "Campus",
                        data: "campus"
                    },
                    {
                        data: null,
                        title: "Opciones",
                        orderable: false,
                        render: function (data) {
                            return `<button type="button" class="btn btn-danger m-btn btn-sm m-btn--icon btn-delete" data-id="${data.id}"><i class="la la-trash"></i></button>`;
                        }
                    }
                ]
            },
            init: function () {
                datatable.teacher.object = $("#teacher-table").DataTable(datatable.teacher.options);

                $("#teacher-table").on("click", ".btn-delete", function (e) {
                    var id = $(this).data("id");

                    swal({
                        title: "¿Está seguro?",
                        text: "El usuario seleccionado será removido de la lista de supervisores",
                        type: "warning",
                        showCancelButton: true,
                        confirmButtonText: "Si, eliminarlo",
                        confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                        cancelButtonText: "Cancelar"
                    }).then(function (result) {
                        if (result.value) {
                            $.ajax({
                                url: "/admin/examen-admision/asignacion/docentes/eliminar",
                                type: "POST",
                                data: {
                                    id: id
                                },
                                success: function () {
                                    datatable.teacher.reload();
                                    toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                                },
                                error: function () {
                                    toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                                }
                            });
                        }
                    });
                });
            },
            reload: function () {
                datatable.teacher.object.ajax.reload();
            }
        },
    };

    function getClientSideDataTableConfiguration() {
        return {
            dom: '<"top"i>rt<"bottom"flp><"clear">',
            responsive: true,
            processing: true,
            serverSide: false,
            filter: false,
            lengthChange: true,
            ordering: false,
            orderMulti: false,
            pageLength: 5,
            paging: true,
            pagingType: "full_numbers",
            language: {
                "processing": "<div class='overlay custom-loader-background'><i class='fa fa-cog fa-spin custom-loader-color'></i></div>",
                "lengthMenu": "",
                "infoEmpty": "",
                "zeroRecords": "No existen registros",
                "info": "",
                "infoFiltered": "_MAX_ / _TOTAL_",
                "paginate": {
                    "next": ">>",
                    "previous": "<<"
                }
            },
            columns: [
                {
                    title: "Id",
                    visible: false
                },
                {
                    title: "Nombre"
                },
                //{
                //    data: null,
                //    title: "Eliminar",
                //    render: function (data) {
                //        console.log(data);
                //        return `<button type="button" class="btn btn-danger m-btn btn-sm m-btn--icon career-delete" data-id="${data[0]}"><i class="la la-trash"></i></button>`;
                //    }
                //}
            ]
        };
    }

    var form = {

        add: {
            init: function () {
                $("#add-form").validate({
                    submitHandler: function (e) {
                        $(".btn-submit").addLoader();
                        var formData = new FormData(e);

                        var indexes = datatable.careers.object
                            .rows()
                            .column(0)
                            .data();

                        for (var x = 0; x < indexes.length; x++) {
                            formData.append(`Careers[${x}]`, indexes[x]);
                        }

                        $.ajax({
                            url: $(e).attr("action"),
                            type: "POST",
                            data: formData,
                            processData: false,
                            contentType: false
                        }).done(function () {
                            $("#classroom_modal").modal("hide");

                            $("#add_form_msg").addClass("m--hide");

                            toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);

                            datatable.classroom.reload();
                            datatable.careers.object.clear().draw();
                        }).fail(function (e) {
                            if (e.responseText !== null && e.responseText !== "") $("#add_form_msg_txt").html(e.responseText);
                            else $("#add_form_msg_txt").html(_app.constants.ajax.message.error);

                            $("#add_form_msg").removeClass("m--hide").show();
                        }).always(function () {
                            $(".btn-submit").removeLoader();
                        });
                    }
                });
                datatable.careers.init();
            }
        },
        edit: {
            init: function () {
                $("#edit-form").validate({
                    submitHandler: function (e) {
                        $(".btn-submit").addLoader();

                        var formData = new FormData(e);

                        var indexes = datatable.careers.objectedit
                            .rows()
                            .column(0)
                            .data();

                        for (var x = 0; x < indexes.length; x++) {
                            formData.append(`Careers[${x}]`, indexes[x]);
                        }
                        $.ajax({
                            url: $(e).attr("action"),
                            type: "POST",
                            data: formData,
                            processData: false,
                            contentType: false
                        }).done(function () {
                            $("#edit_classroom_modal").modal("hide");

                            $("#edit_form_msg").addClass("m--hide");

                            toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);

                            datatable.classroom.reload();
                            //select.careers.
                        }).fail(function (e) {
                            if (e.responseText !== null && e.responseText !== "") $("#edit_form_msg_txt").html(e.responseText);
                            else $("#edit_form_msg_txt").html(_app.constants.ajax.message.error);

                            $("#edit_form_msg").removeClass("m--hide").show();
                        }).always(function () {
                            $(".btn-submit").removeLoader();
                        });
                    }
                });
                datatable.careers.initedit();
            },
            load: function (id, classroom, classroomName, capacity, teachers, careers) {
                $("#eId").val(id);

                var $option = $("<option selected></option>").val(classroom).text(classroomName);

                $("#eClassroomId").append($option).trigger("change");

                $("#eVacancies").val(capacity);

                $('#eTeachers').val(null).trigger('change');
                $.each(teachers, function (i, item) {
                    var option = new Option(teachers[i].name, teachers[i].teacherId, true, true);
                    $("#eTeachers").append(option);
                });
                $("#eTeachers").trigger("change");

                //datatable.careers.initedit();
                datatable.careers.objectedit
                    .rows()
                    .remove()
                    .draw();

                for (var i = 0; i < careers.length; i++) {
                    var indexes = datatable.careers.objectedit
                        .rows()
                        .indexes()
                        .filter(function (value, index) {
                            return careers[i].careerId === datatable.careers.objectedit.row(value).data()[0];
                        });
                    datatable.careers.objectedit.rows(indexes).remove().draw();
                    datatable.careers.objectedit.row.add([
                        careers[i].careerId, careers[i].name
                    ]).draw(false);
                }


                $("#edit_classroom_modal").modal("toggle");
            }
        },
        delete: {
            confirmation: function (id) {
                swal({
                    title: "¿Está seguro?",
                    text: "Se eliminará el aula seleccionada. Si ya se asignó a los alumnos, estos serán removidos para que se realice una nueva asignación.",
                    type: "warning",
                    showCancelButton: true,
                    confirmButtonText: "Si",
                    confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                    cancelButtonText: "Cancelar"
                }).then(function (result) {
                    if (result.value) {
                        $.ajax({
                            url: "/admin/examen-admision/asignacion/aulas/eliminar".proto().parseURL(),
                            type: "POST",
                            data: {
                                id: id
                            },
                            success: function () {
                                toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                                datatable.classroom.reload();
                                datatable.postulant.reload();
                            },
                            error: function () {
                                toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                            }
                        });
                    }
                });
            }
        },
        building: {
            add: {
                init: function () {
                    $("#add-building-form").validate({
                        submitHandler: function (e) {
                            $(".btn-submit").addLoader();
                            var formData = new FormData(e);

                            var indexes = datatable.careers.objectBuilding
                                .rows()
                                .column(0)
                                .data();

                            for (var x = 0; x < indexes.length; x++) {
                                formData.append(`Careers[${x}]`, indexes[x]);
                            }

                            $.ajax({
                                url: $(e).attr("action"),
                                type: "POST",
                                data: formData,
                                processData: false,
                                contentType: false
                            }).done(function () {
                                $("#building_modal").modal("hide");

                                $("#add_form_msg_2").addClass("m--hide");

                                toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);

                                datatable.classroom.reload();
                                datatable.careers.objectBuilding.clear().draw();
                            }).fail(function (e) {
                                if (e.responseText !== null && e.responseText !== "") $("#add_form_msg_txt_2").html(e.responseText);
                                else $("#add_form_msg_txt_2").html(_app.constants.ajax.message.error);

                                $("#add_form_msg_2").removeClass("m--hide").show();
                            }).always(function () {
                                $(".btn-submit").removeLoader();
                            });
                        }
                    });

                    datatable.careers.initBuilding();
                }
            }
        },
        teacher: {
            create: {
                init: function () {
                    $("#add-teacher-form").validate({
                        submitHandler: function (e) {
                            mApp.block("#teacher-modal .modal-content");

                            $.ajax({
                                url: $(e).attr("action"),
                                type: "POST",
                                data: $(e).serialize()
                            }).done(function () {
                                $("#teacher-modal").modal("hide");
                                $("#add-teacher-alert").addClass("m--hide");

                                toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                                datatable.teacher.reload();
                                $(".select2-teachers").val('').trigger('change');
                            }).fail(function (e) {
                                if (e.responseText !== null && e.responseText !== "") $("#add-teacher-alert-txt").html(e.responseText);
                                else $("#add-teacher-alert-txt").html(_app.constants.ajax.message.error);

                                $("#add-teacher-alert").removeClass("m--hide").show();
                            }).always(function () {
                                mApp.unblock("#teacher-modal .modal-content");
                            });
                        }
                    });
                }
            }
        },
        upload: {
            init: function () {
                $("#upload-form").validate({
                    submitHandler: function (e) {
                        $(".btn-submit").addLoader();
                        var formData = new FormData(e);

                        $.ajax({
                            url: $(e).attr("action"),
                            type: "POST",
                            data: formData,
                            processData: false,
                            contentType: false
                        })
                            .done(function (result) {
                                $("#upload-modal").modal("hide");
                                $(".m-alert").addClass("m--hide");

                                toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                                datatable.postulant.reload();

                                if (result != null && result != '') {
                                    $("#btn-observations").show();
                                    $("#observations-text").text(result);
                                }
                                else {
                                    $("#btn-observations").hide();
                                    $("#observations-text").text(null);
                                }
                            })
                            .fail(function (e) {
                                if (e.responseText !== null && e.responseText !== "")
                                    $("#upload-alert-txt").html(e.responseText);
                                else
                                    $("#upload-alert-txt").html(_app.constants.ajax.message.error);

                                $("#upload-alert").removeClass("m--hide").show();
                            })
                            .always(function () {
                                $(".btn-submit").removeLoader();
                            });
                    }
                });
            }
        },
        init: function () {
            form.add.init();
            form.edit.init();

            form.building.add.init();
            form.teacher.create.init();

            form.upload.init();
        }
    };

    var select = {
        classrooms: {
            init: function () {
                //$.ajax({
                //    url: ("/aulas/v2/get").proto().parseURL()
                //}).done(function (data) {
                //    $("#ClassroomId").select2({
                //        dropdownParent: $("#classroom_modal"),
                //        data: data.items,
                //        minimumResultsForSearch: 10,
                //        placeholder: "Seleccione un aula"
                //    });

                //    $("#eClassroomId").select2({
                //        dropdownParent: $("#edit_classroom_modal"),
                //        data: data.items,
                //        minimumResultsForSearch: 10,
                //        placeholder: "Seleccione un aula"
                //    });
                //});

                $("#ClassroomId").select2({
                    dropdownParent: $("#classroom_modal"),
                    //data: data.items,
                    placeholder: "Seleccione un aula",

                    ajax: {
                        delay: 1000,
                        url: "/aulas/v2/get".proto().parseURL(),
                        dataType: "json",
                        data: function (params) {
                            return {
                                term: params.term,
                                page: params.page
                            };
                        },
                        processResults: function (data, params) {
                            return {
                                results: data.items
                            };
                        },
                        cache: true
                    },
                    escapeMarkup: function (markup) {
                        return markup;
                    },
                    //minimumInputLength: 3
                });

                $("#ClassroomId").change(function () {
                    var data = $(this).select2('data');
                    $('#Vacancies').val(data[0].capacity);
                });

                $("#eClassroomId").select2({
                    dropdownParent: $("#edit_classroom_modal"),
                    placeholder: "Seleccione un aula",
                    ajax: {
                        delay: 1000,
                        url: "/aulas/v2/get".proto().parseURL(),
                        dataType: "json",
                        data: function (params) {
                            return {
                                term: params.term,
                                page: params.page
                            };
                        },
                        processResults: function (data, params) {
                            return {
                                results: data.items
                            };
                        },
                        cache: true
                    },
                    escapeMarkup: function (markup) {
                        return markup;
                    },
                    //minimumInputLength: 3
                });

                $("#eClassroomId").change(function () {
                    var data = $(this).select2('data');
                    $('#eVacancies').val(data[0].capacity);
                });
            }
        },
        building: {
            init: function () {
                $.ajax({
                    url: ("/sedes/pabellones/get").proto().parseURL()
                }).done(function (data) {
                    $("#BuildingId").select2({
                        data: data.items,
                        minimumResultsForSearch: -1,
                        placeholder: "Seleccione un pabellón"
                    });
                });
            }
        },
        teachers: {
            init: function () {
                $(".select2-teachers").select2({
                    width: "100%",
                    placeholder: "Buscar supervisor...",
                    ajax: {
                        url: `/admin/examen-admision/asignacion/${$("#Id").val()}/docentes-disponibles/get`.proto().parseURL(),
                        dataType: "json",
                        data: function (params) {
                            return {
                                term: params.term,
                                page: params.page
                            };
                        },
                        processResults: function (data, params) {
                            return {
                                results: data.items
                            };
                        },
                        cache: true
                    },
                    escapeMarkup: function (markup) {
                        return markup;
                    },
                    minimumInputLength: 3
                });
            }
        },
        careers: {
            init: function () {
                $.ajax({
                    url: "/carreras/get".proto().parseURL()
                }).done(function (result) {
                    //$(".select2-careers, .select2-careers-2").select2({
                    //    placeholder: "Seleccione Carrera(s)",
                    //    data: result.items
                    //});

                    $("#add-career-select").select2({
                        placeholder: "Seleccione una escuela",
                        data: result.items,
                        dropdownParent: $("#classroom_modal")
                    });
                    $("#edit-career-select").select2({
                        placeholder: "Seleccione una escuela",
                        data: result.items,
                        dropdownParent: $("#edit_classroom_modal")
                    });
                    $("#building-career-select").select2({
                        placeholder: "Seleccione una escuela",
                        data: result.items,
                        dropdownParent: $("#building_modal")
                    });
                });
            }
        },
        channels: {
            init: function () {
                $.ajax({
                    url: `/admin/examen-admision/${$("#Id").val()}/canales/get`.proto().parseURL()
                }).done(function (result) {
                    $(".select2-channel, .select2-channel-2").select2({
                        placeholder: "Seleccione un canal",
                        data: result.items,
                        minimumResultsForSearch: -1
                    });
                });

                $("#addloadcareers").on("click", function () {
                    var id = $("#ChannelId").val();

                    if (id === "" || id === _app.constants.guid.empty) {
                        toastr.error("Por favor seleccione un canal", _app.constants.toastr.title.error);
                        return;
                    }

                    mApp.block("#classroom_modal .modal-content");

                    $.ajax({
                        url: `/canales/${id}/carreras/get`.proto().parseURL()
                    })
                        .done(function (result2) {
                            datatable.careers.object.clear().draw();
                            for (var i = 0; i < result2.items.length; i++) {
                                var indexes = datatable.careers.object
                                    .rows()
                                    .indexes()
                                    .filter(function (value, index) {
                                        return result2.items[i].id === datatable.careers.object.row(value).data()[0];
                                    });
                                datatable.careers.object.rows(indexes).remove().draw();
                                datatable.careers.object.row.add([
                                    result2.items[i].id, result2.items[i].text
                                ]).draw(false);
                            }
                        })
                        .fail(function () {
                            toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                        })
                        .always(function () {
                            mApp.unblock("#classroom_modal .modal-content");
                        });
                });

                $("#editloadcareers").on("click", function () {
                    var id = $("#eChannel").val();
                    if (id === "" || id === _app.constants.guid.empty) {
                        toastr.error("Por favor seleccione un canal", _app.constants.toastr.title.error);
                        return;
                    }

                    mApp.block("#edit_classroom_modal .modal-content");

                    $.ajax({
                        url: `/canales/${id}/carreras/get`.proto().parseURL()
                    })
                        .done(function (result2) {
                            datatable.careers.objectedit.clear().draw();
                            for (var i = 0; i < result2.items.length; i++) {
                                var indexes = datatable.careers.objectedit
                                    .rows()
                                    .indexes()
                                    .filter(function (value, index) {
                                        return result2.items[i].id === datatable.careers.objectedit.row(value).data()[0];
                                    });
                                datatable.careers.objectedit.rows(indexes).remove().draw();
                                datatable.careers.objectedit.row.add([
                                    result2.items[i].id, result2.items[i].text
                                ]).draw(false);
                            }
                        })
                        .fail(function () {
                            toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                        })
                        .always(function () {
                            mApp.unblock("#edit_classroom_modal .modal-content");
                        });
                });

                $("#bloadcareers").on("click", function () {
                    var id = $("#bChannel").val();

                    if (id === "" || id === _app.constants.guid.empty) {
                        toastr.error("Por favor seleccione un canal", _app.constants.toastr.title.error);
                        return;
                    }

                    mApp.block("#building_modal .modal-content");

                    $.ajax({
                        url: `/canales/${id}/carreras/get`.proto().parseURL()
                    })
                        .done(function (result2) {
                            datatable.careers.objectBuilding.clear().draw();
                            for (var i = 0; i < result2.items.length; i++) {
                                var indexes = datatable.careers.objectBuilding
                                    .rows()
                                    .indexes()
                                    .filter(function (value, index) {
                                        return result2.items[i].id === datatable.careers.objectBuilding.row(value).data()[0];
                                    });
                                datatable.careers.objectBuilding.rows(indexes).remove().draw();
                                datatable.careers.objectBuilding.row.add([
                                    result2.items[i].id, result2.items[i].text
                                ]).draw(false);
                            }
                        })
                        .fail(function () {
                            toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                        })
                        .always(function () {
                            mApp.unblock("#building_modal .modal-content");
                        });
                });

                $("#addloadcareersDelete").click(function () {
                    datatable.careers.object.clear().draw();
                });
                $("#editloadcareersDelete").click(function () {
                    datatable.careers.objectedit.clear().draw();
                });
                $("#bloadcareersDelete").click(function () {
                    datatable.careers.objectBuilding.clear().draw();
                });
            }
        }
    };

    var events = {
        init: function () {
            var id = $("#Id").val();
            $(".btn-asign")
                .on("click", function () {
                    swal({
                        title: "¿Realizar la asignacion de postulantes?",
                        text: "Se realizará la asignación de postulantes a las aulas, en caso de existir postulantes asignados, serán removidos y reasignados.",
                        type: "warning",
                        showCancelButton: true,
                        confirmButtonText: "Si",
                        confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                        cancelButtonText: "Cancelar"
                    }).then(function (result) {
                        if (result.value) {
                            mApp.block("#m_portlet_tab_1_1");
                            $.ajax({
                                url: "/admin/examen-admision/asignacion/postulantes/asignar".proto().parseURL(),
                                type: "POST",
                                data: {
                                    id: id
                                },
                                success: function () {
                                    datatable.postulant.reload();
                                    toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                                },
                                error: function (e) {
                                    console.log(e.responseText);

                                    if (e.responseText !== undefined && e.responseText !== "") {
                                        toastr.error(e.responseText, _app.constants.toastr.title.error);
                                    }
                                    else {
                                        toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                                    }

                                },
                                complete: function () {

                                    mApp.unblock("#m_portlet_tab_1_1");
                                }
                            });
                        }
                    });
                });

            $(".pdf-dowmload")
                .on("click", function () {
                    window.open(`/admin/examen-admision/asignacion/${id}/aulas/get/pdf`.proto().parseURL(), "_blank");
                });
            $(".pdf-dowmload-classroom")
                .on("click", function () {
                    window.open(`/admin/examen-admision/asignacion/postulantes/descargar-pdf?id=${id}`.proto().parseURL(), "_blank");
                });
            $("#addcareerbtn").on("click", function () {
                var careerid = $("#add-career-select").val();
                if (careerid === "" || careerid === _app.constants.guid.empty) {
                    toastr.error("Por favor seleccione una carrera", _app.constants.toastr.title.error);
                    return;
                }

                var careername = $("#add-career-select").select2('data')[0].text;

                datatable.careers.object.clear().draw();
                datatable.careers.object.row.add([
                    careerid, careername
                ]).draw(false);

                //var indexes = datatable.careers.object
                //    .rows()
                //    .indexes()
                //    .filter(function (value, index) {
                //        return careerid === datatable.careers.object.row(value).data()[0];
                //    });

                //if (indexes.length == 0) {
                //    datatable.careers.object.rows(indexes).remove().draw();
                //    datatable.careers.object.row.add([
                //        careerid, careername
                //    ]).draw(false);

                //} else {
                //    toastr.error("Carrera agregada anteriormente", _app.constants.toastr.title.error);
                //    return;
                //}
            });
            $("#editcareersbtn").on("click", function () {
                var careerid = $("#edit-career-select").val();
                if (careerid === "" || careerid === _app.constants.guid.empty) {
                    toastr.error("Por favor seleccione una carrera", _app.constants.toastr.title.error);
                    return;
                }

                var careername = $("#edit-career-select").select2('data')[0].text;

                datatable.careers.objectedit.clear().draw();
                datatable.careers.objectedit.row.add([
                    careerid, careername
                ]).draw(false);

            });

            $("#bcareerbtn").on("click", function () {
                var careerid = $("#building-career-select").val();
                if (careerid === "" || careerid === _app.constants.guid.empty) {
                    toastr.error("Por favor seleccione una carrera", _app.constants.toastr.title.error);
                    return;
                }
                var careername = $("#building-career-select").select2('data')[0].text;

                datatable.careers.objectBuilding.clear().draw();
                datatable.careers.objectBuilding.row.add([
                    careerid, careername
                ]).draw(false);
            });

            $(".btn-asign-teachers")
                .on("click", function () {
                    swal({
                        title: "¿Realizar la asignacion de supervisores?",
                        text: "Se realizará la asignación de supervisores a las aulas, en caso de existir asignados, serán removidos y reasignados.",
                        type: "warning",
                        showCancelButton: true,
                        confirmButtonText: "Si",
                        confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                        cancelButtonText: "Cancelar"
                    }).then(function (result) {
                        if (result.value) {
                            mApp.block("#m_portlet_tab_1_2");
                            $.ajax({
                                url: "/admin/examen-admision/asignacion/docentes/asignar".proto().parseURL(),
                                type: "POST",
                                data: {
                                    id: id
                                },
                                success: function () {
                                    datatable.teacher.reload();
                                    toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                                },
                                error: function (e) {
                                    if (e.responseText !== undefined && e.responseText !== "") {
                                        toastr.error(e.responseText, _app.constants.toastr.title.error);
                                    }
                                    else {
                                        toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                                    }
                                },
                                complete: function () {

                                    mApp.unblock("#m_portlet_tab_1_2");
                                }
                            });
                        }
                    });
                });


            $(".btn-download-teacher-card").on("click", function () {
                var route = `/admin/examen-admision/asignacion/${id}/docentes/generar-carne`;
                window.open(route, "_blank");
            });

            $('#classroom_modal').on('hidden.bs.modal', function () {
                $('#ClassroomId').val(null).trigger('change');
                $('#Vacancies').val(0);
                $('#ChannelId').val(null).trigger('change');
                $('#add-career-select').val(null).trigger('change');
                $("#add_form_msg").addClass("m--hide");
                datatable.careers.object.clear().draw();
            });

            $('#edit_classroom_modal').on('hidden.bs.modal', function () {
                $('#eClassroomId').val(null).trigger('change');
                $('#eVacancies').val(0);
                $('#eChannel').val(null).trigger('change');
                $('#edit-career-select').val(null).trigger('change');
                $("#edit_form_msg").addClass("m--hide");
                datatable.careers.objectedit.clear().draw();
            });

            $('#building_modal').on('hidden.bs.modal', function () {
                $('#BuildingId').val(null).trigger('change');
                $('#bVacancies').val(0);
                $('#bChannel').val(null).trigger('change');
                $('#building-career-select').val(null).trigger('change');
                $("#add_form_msg_2").addClass("m--hide");
                datatable.careers.objectBuilding.clear().draw();
            });
        }
    };

    return {
        init: function () {
            datatable.classroom.init();
            select.classrooms.init();
            select.teachers.init();
            select.careers.init();
            select.building.init();
            select.channels.init();
            datatable.postulant.init();
            datatable.teacher.init();

            form.init();

            events.init();
        }
    };
}();

$(function () {
    InitApp.init();
});
