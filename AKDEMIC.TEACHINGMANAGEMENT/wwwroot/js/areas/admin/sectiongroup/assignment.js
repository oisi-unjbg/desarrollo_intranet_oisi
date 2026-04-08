var assignment = function () {

    var groupsSelect = null;

    var datatable = {
        studentGroups : {
            objects: [],
            getOptions: function (sectionGroupId) {
                var options = {
                    ajax: {
                        url: `/admin/gestion-grupos-seccion/get-alumnos-seccion`.proto().parseURL(),
                        type: "GET",
                        dataType: "JSON",
                        data: function (data) {
                            data.sectionId = $("#SectionId").val();
                            data.sectionGroupId = sectionGroupId;
                        }
                    },
                    pageLength: 10,
                    columns: [
                        {
                            data: "username",
                            title: "Usuario",
                            orderable : false
                        },
                        {
                            data: "fullname",
                            title: "Nombre Completo",
                            orderable: false
                        },
                        {
                            data: "dni",
                            title: "DNI",
                            orderable: false
                        },
                        {
                            data: null,
                            title: "Opciones",
                            orderable: false,
                            render: function (row) {
                                var tmp = "";
                                tmp += `<select class='m-select2 select-student-section' data-id=${row.id}>`;
                                tmp += `<option "selected" ${(row.sectionGroupId === null ? "selected" : "")}>Sin Asignar</option>`;
                                $.each(groupsSelect, function (i, v) {
                                    var selected = v.id === row.sectionGroupId ? "selected" : "";
                                    tmp += `<option value='${v.id}' ${selected}>${v.text}</option>`;
                                });
                                tmp += "/select>";
                                return tmp;
                            }
                        }
                    ],
                    dom: 'Bfrtip',
                    buttons: [
                        {
                            text: "Excel",
                            action: function () {
                                var sectionId = $("#SectionId").val();

                                var url = `/admin/gestion-grupos-seccion/reporte-sub-grupo-seccion-excel/${sectionId}/${sectionGroupId}`;
                                window.open(url, "_blank");
                            }
                        },
                        {
                            text: "Pdf",
                            action: function () {
                                var sectionId = $("#SectionId").val();

                                var url = `/admin/gestion-grupos-seccion/reporte-sub-grupo-seccion-pdf/${sectionId}/${sectionGroupId}`;
                                window.open(url, "_blank");
                            }
                        },
                    ],
                    initComplete: function () {
                        select2.sectionGroup.load();
                    },
                    fnDrawCallback: function () {
                        select2.sectionGroup.load();
                    }
                };

                return options;
            },
            load: function () {
                $(".datatable_container").each(function (i, v) {
                    var sectionGroupId = $(this).find(".sectionGroupId").val();
                    var table = $(this).find(".table_students").DataTable(datatable.studentGroups.getOptions(sectionGroupId));
                    datatable.studentGroups.objects.push(table);
                });
            },
            reload: function () {
                $.each(datatable.studentGroups.objects, function (i, v) {
                    v.ajax.reload();
                });
            },
            init: function () {
                this.load();
            }
        },
        studentSection: {
            object: null,
            options: {
                ajax: {
                    url: `/admin/gestion-grupos-seccion/get-alumnos-seccion`.proto().parseURL(),
                    type: "GET",
                    dataType: "JSON",
                    data: function (data) {
                        data.searchValue = $("#search_student_section").val();
                        data.sectionId = $("#SectionId").val();
                    }
                },
                pageLength: 10,
                columns: [
                    {
                        data: "username",
                        title: "Usuario",
                        orderable : false
                    },
                    {
                        data: "fullname",
                        title: "Nombre Completo",
                        orderable: false
                    },
                    {
                        data: null,
                        title: "Opciones",
                        orderable: false,
                        render: function (row) {
                            var tmp = "";
                            tmp += `<select class='m-select2 select-student-section' data-id=${row.id}>`;
                            tmp += `<option "selected" ${(row.sectionGroupId === null ? "selected":"")}>Sin Asignar</option>`;
                            $.each(groupsSelect, function (i, v) {
                                var selected = v.id === row.sectionGroupId ? "selected" : "";
                                tmp += `<option value='${v.id}' ${selected}>${v.text}</option>`;
                            });
                            tmp += "/select>";
                            return tmp;
                        }
                    }
                ],
                initComplete: function () {
                    select2.sectionGroup.load();
                },
                fnDrawCallback: function () {
                    select2.sectionGroup.load();
                }
            },
            reload: function () {
                this.object.ajax.reload();
            },
            events: {
                onSearch: function () {
                    $("#search_student_section").doneTyping(function () {
                        datatable.studentSection.reload();
                    });
                },
                onAssignSectionGroup: function () {
                    $("#student_section_datatable").on("click", ".btn-assign", function () {
                        var studentSectionId = $(this).data("id");
                        modal.studentSections.events.block();
                        $("#edit_student_Section_div").collapse("show");
                        modal.studentSections.events.getStudentSection(studentSectionId);
                        modal.studentSections.form.object.find("[name='StudentSectionId']").val(studentSectionId);
                    });
                },
                init: function () {
                    this.onSearch();
                    this.onAssignSectionGroup();
                }
            },
            init: function () {
                datatable.studentSection.object = $("#student_section_datatable").DataTable(datatable.studentSection.options);
                this.events.init();
            }
        },
        init: function () {
            datatable.studentGroups.init();
            datatable.studentSection.init();
        }
    };

    var events = {
        getGroups: function(){
            $.ajax({
                url: "/secciones-grupos-por-seccion/get?sectionId=" + $("#SectionId").val()
            })
                .done(function (e) {
                    groupsSelect = e;
                    datatable.init();
                });
        },
        OnGroupAlphabetically: function () {
            $("#group_alphabetically").on("click", function () {
                var sectionId = $("#SectionId").val();
                swal({
                    type: "warning",
                    title: "Agrupará los estudiantes alfabéticamente.",
                    text: "¿Seguro que desea continuar?.",
                    confirmButtonText: "Aceptar",
                    showCancelButton: true,
                    showLoaderOnConfirm: true,
                    allowOutsideClick: () => !swal.isLoading(),
                    preConfirm: () => {
                        return new Promise(() => {
                            $.ajax({
                                type: "POST",
                                url: `/admin/gestion-grupos-seccion/agrupar-alfabeticamente?sectionId=${sectionId}`.proto().parseURL()
                            })
                                .done(function () {
                                    datatable.studentGroups.reload();
                                    datatable.studentSection.reload();
                                    swal({
                                        type: "success",
                                        title: "Completado",
                                        text: "Los estudiantes han sido agrupados satisfactoriamente.",
                                        confirmButtonText: "Aceptar"
                                    });
                                })
                                .fail(function (e) {
                                    swal({
                                        type: "error",
                                        title: "Error",
                                        confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                                        confirmButtonText: "Aceptar",
                                        text: e.status === 502 ? "No hay respuesta del servidor" : e.responseText
                                    });
                                });
                        });
                    }
                });
            });
        },
        init: function () {
            this.getGroups();
            this.OnGroupAlphabetically();
        }
    };

    var select2 = {
        sectionGroup: {
            load: function () {
                $(".select-student-section").select2({
                    placeholder: "Seleccionar grupo",
                    minimumResultsForSearch: -1
                });
            },
            events: {
                onChange: function () {
                    $("body").on("change", ".select-student-section", function () {
                        var $input = $(this);
                        var studentSectionId = $(this).data("id");
                        var sectionGroupId = $(this).val();

                        var formData = new FormData();
                        formData.append("StudentSectionId", studentSectionId);
                        formData.append("SectionGroupId", sectionGroupId);

                        $input.attr("disabled", true);

                        $.ajax({
                            url: "/admin/gestion-grupos-seccion/editar-alumno-seccion",
                            type: "POST",
                            data: formData,
                            contentType: false,
                            processData: false
                        })
                            .done(function (e) {
                                toastr.success("Estudiante asignado.", "Hecho!");
                                datatable.studentGroups.reload();
                                datatable.studentSection.reload();
                            })
                            .fail(function (e) {
                                toastr.error("Error al asignar al estudiante.", "Error!");
                            })
                            .always(function () {
                                $input.attr("disabled", false);
                            });

                    });
                },
                init: function () {
                    this.onChange();
                }
            },
            init: function () {
                this.events.init();
            }
        },
        init: function () {
            this.sectionGroup.init();
        }
    };

    return {
        init: function () {
            events.init();
            select2.init();
        }
    };
}();

$(function () {
    assignment.init();
});