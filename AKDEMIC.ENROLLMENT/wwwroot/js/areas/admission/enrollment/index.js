var CareerTable = function () {

    var typeSwal = function (id, postulants) {

        var html = "";
        html += `<label class="text-left">
                    Los estudiantes serán <strong>asignados</strong> en el orden indicado. Posteriormente se podrá <strong>modificar</strong> de manera manual
                </label>
                <div id="groups_container" class="m-form__group form-group">
                    <br>
					<div class="m-radio-list">
						<label class="m-radio m-radio--bold">
						    <input type="radio" name="order_type" value="1" checked> Orden aleatorio
						    <span></span>
						</label>
						<label class="m-radio m-radio--bold">
						    <input type="radio" name="order_type" value="2"> Orden alfabético
						    <span></span>
						</label>						
					</div>
				</div>`;

        swal({
            title: "Seleccione el tipo de asignación",
            html: html,
            confirmButtonText: "Confirmar",
            showCancelButton: true,
            cancelButtonText: "Cancelar",
            preConfirm: () => {
                return new Promise((resolve) => {
                    $("#groups_container input").attr("disabled", true);
                    swal.showLoading();
                    $.ajax({
                        url: "/matricula/admision/iniciar".proto().parseURL(),
                        type: "POST",
                        data: {
                            //Groups: groups,
                            //SortBy: 1,
                            CareerId: id,
                            SortBy: $('input[name=order_type]:checked').val()
                        }
                    })
                        .done(function () {

                            datatable.careers.reload();

                            swal({
                                type: "success",
                                title: "Completado",
                                text: "Se crearon las secciones con éxito",
                                confirmButtonText: "Ver Secciones",
                                showCancelButton: true,
                                cancelButtonText: "Ver Horarios"
                            }).then((result) => {
                                if (result.value) {
                                    mApp.blockPage();
                                    window.location.href = ("/matricula/admision/alumnos/" + id).proto().parseURL();
                                } else if (result.dismiss === swal.DismissReason.cancel) {
                                    mApp.blockPage();
                                    //window.location.href = ("/matricula/admision/horarios/" + id).proto().parseURL();
                                    window.location.href = "/admin/cursos".proto().parseURL();
                                }

                            });
                        })
                        .fail(function (result) {
                            swal.showValidationError(
                                result.responseText
                            );
                            swal.hideLoading();

                            $(".swal2-buttonswrapper").removeClass("swal2-loading");
                            $(".swal2-buttonswrapper button").attr("disabled", false);
                            $("#groups_container input").attr("disabled", false);
                        });
                });
            }
        });
    };

    var groupSwal = function (id, postulants) {
        swal({
            title: "¿En cuántos grupos desea dividirlo?",
            text: postulants + " estudiantes",
            input: "number",
            inputPlaceholder: "Grupos",
            currentProgressStep: 0,
            confirmButtonText: "Siguiente &rarr;",
            progressSteps: ["1", "2", "3"],
            showCancelButton: true,
            cancelButtonText: "Cancelar",
            inputValidator: (value) => {
                return !value && "Necesitas ingresar un número";
            },
            preConfirm: (value) => {
                return new Promise((resolve) => {
                    if (isNaN(value)) {
                        swal.showValidationError(
                            "Necesitas ingresar un número."
                        );
                    }
                    if (!(/^[1-9][0-9]+$/.test(value)) && !(/^[1-9]$/.test(value))) {
                        swal.showValidationError(
                            "Necesitas ingresar un número entero válido."
                        );
                    }
                    var number = parseInt(value);
                    if (number < 1) {
                        swal.showValidationError(
                            "Debe haber al menos 1 grupo."
                        );
                    } else if (number > 99) {
                        swal.showValidationError(
                            "Debe haber menos de 99 grupos."
                        );
                    }
                    resolve();
                });
            }
        }).then((result) => {
            if (result.value) {
                var html = "";
                var defaultVacancies = Math.ceil(postulants / result.value);
                html +=
                    '<div id="swal2-content" class="swal2-content" style="display: block;">Se necesita un <strong>código único</strong> y <strong>número de vacantes</strong> por cada sección</div>';
                html += '<div id="groups_container">';
                for (var i = 0; i < result.value; ++i) {
                    html += '<div class="row">';
                    html += '<div style="width:25%;padding:4vh 0 4vh 0;font-size:100%;"><strong>Sección #' + (i + 1) + ":</strong></div>";
                    html += "<input class='swal2-input' style='width:30%; margin-left:5px; margin-right:1px;' id='code" + i + "' placeholder='Código'/>";
                    html += "<input class='swal2-input' style='width:35%; margin-left:5px; margin-right:1px;' id='vacancies" + i + "' placeholder='Vacantes' type='number' value='" + defaultVacancies + "' min='1' />";
                    html += "</div>";
                }
                html += "</div>";

                swal({
                    title: "Complete la información de las Secciones",
                    html: html,
                    currentProgressStep: 1,
                    confirmButtonText: "Confirmar",
                    progressSteps: ["1", "2", "3"],
                    showCancelButton: true,
                    cancelButtonText: "Cancelar",
                    preConfirm: () => {
                        return new Promise((resolve) => {
                            var groups = [];
                            for (var i = 0; i < result.value; ++i) {
                                var code = $("#code" + i).val();
                                var vacancies = $("#vacancies" + i).val();
                                if (code.length === 0) {
                                    swal.showValidationError("El campo código es obligatorio.");
                                    return;
                                }
                                if (vacancies.length === 0) {
                                    swal.showValidationError("El campo vacantes es obligatorio.");
                                    return;
                                }
                                if (isNaN(vacancies)) {
                                    swal.showValidationError("El campo vacantes debe ser un número.");
                                    return;
                                }
                                if (!(/^[1-9][0-9]+$/.test(vacancies)) && !(/^[0-9]$/.test(vacancies))) {
                                    swal.showValidationError("El campo vacantes debe ser un número entero.");
                                    return;
                                }
                                var vacanciesNumber = parseInt(vacancies);
                                if (vacanciesNumber < 0) {
                                    swal.showValidationError("El campo vacantes debe ser un número entero positivo.");
                                    return;
                                }
                                var newgroup = { Code: code, Vacancies: vacanciesNumber };
                                if (groups.filter(function (e) { return e.Code === newgroup.Code; }).length > 0) {
                                    swal.showValidationError("Presenta códigos repetidos.");
                                    return;
                                }
                                groups.push(newgroup);
                            }

                            $(".swal2-buttonswrapper button").attr("disabled", true);
                            $("#groups_container input").attr("disabled", true);

                            swal.showLoading();

                            $.ajax({
                                url: "/matricula/admision/iniciar".proto().parseURL(),
                                type: "POST",
                                data: {
                                    Groups: groups,
                                    SortBy: 1,
                                    CareerId: id
                                }
                            }).done(function () {

                                datatable.reload();

                                swal({
                                    type: "success",
                                    title: "Completado",
                                    text: "Se crearon las secciones con éxito",
                                    confirmButtonText: "Ver Secciones",
                                    currentProgressStep: 3,
                                    showCancelButton: true,
                                    progressSteps: ["1", "2", "3"],
                                    cancelButtonText: "Ver Horarios"
                                }).then((result) => {
                                    if (result.value) {
                                        mApp.blockPage();
                                        window.location.href = ("/matricula/admision/alumnos/" + id).proto().parseURL();

                                    } else if (result.dismiss === swal.DismissReason.cancel) {
                                        mApp.blockPage();
                                        //window.location.href = ("/matricula/admision/horarios/" + id).proto().parseURL();
                                        window.location.href = "/admin/cursos".proto().parseURL();
                                    }

                                });
                            })
                                .fail(function (result) {
                                    swal.showValidationError(
                                        result.responseText
                                    );
                                    swal.hideLoading();

                                    $(".swal2-buttonswrapper").removeClass("swal2-loading");
                                    $(".swal2-buttonswrapper button").attr("disabled", false);
                                    $("#groups_container input").attr("disabled", false);
                                });
                        });
                    }
                });
            }
        });
    };

    var datatable = {
        careers: {
            object: null,
            options: {
                data: {
                    source: {
                        read: {
                            method: "GET",
                            url: "/matricula/admision/get".proto().parseURL()
                        }
                    }
                },
                sortable: false,
                pagination: false,
                columns: [
                    {
                        field: "name",
                        title: "Escuela Profesional"
                    },
                    {
                        field: "faculty",
                        title: "Facultad"
                    },
                    {
                        field: "postulants",
                        title: "Ingresantes",
                        textAlign: "right"
                    },
                    {
                        field: "options",
                        title: "Matrícula",
                        template: function (row) {
                            if (row.finished) return "<span>Finalizado</span>";

                            if (row.active) return '<a href="' + ("/matricula/admision/alumnos/" + row.id).proto().parseURL() + '" class="btn btn-info btn-sm m-btn m-btn--icon"><span><i class="la la-group"></i><span> Alumnos </span></span></a> ' +
                                '<a href="' + ("/admin/cursos").proto().parseURL() + '" target="_blank" class="btn btn-success btn-sm m-btn m-btn--icon"><span><i class="la la-calendar"></i><span> Horarios </span></span></a> ' +
                                '<button data-id="' + row.id + '" class="btn btn-danger btn-sm m-btn m-btn--icon finished"><span><i class="la la-flag-checkered"></i><span> Finalizar </span></span></button>';

                            return '<button data-id="' + row.id + '" data-count="' + row.postulants + '" class="btn btn-outline-info btn-sm m-btn m-btn--icon start"><span><i class="la la-file-text"></i><span> Iniciar </span></span></button> '
                                + `<button data-id="${row.id}" class="btn btn-info btn-sm m-btn m-btn--icon list-students"><span><i class="la la-group"></i><span> Alumnos </span></span></button>`;
                        }
                    }
                ]
            },
            load: function (faculty) {
                if (faculty !== null)
                    this.options.data.source.read.url = (`/matricula/admision/get/${faculty}`).proto().parseURL();
                else
                    this.options.data.source.read.url = ("/matricula/admision/get").proto().parseURL();

                if (this.object !== undefined && this.object !== null) this.object.destroy();

                this.object = $(".m-datatable").mDatatable(this.options);

                $(".m-datatable")
                    .on("click", ".start", function () {
                        var id = $(this).data("id");
                        var count = $(this).data("count");

                        typeSwal(id, count);
                        //groupSwal(id, count);
                    })
                    .on("click", ".finished", function () {
                        var id = $(this).data("id");

                        swal({
                            title: "Confirmar matrícula",
                            text: "Los estudiantes serán matriculados en las secciones indicadas y no podrá ser modificado.",
                            type: "warning",
                            showCancelButton: true,
                            confirmButtonText: "Si, finalizar",
                            confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                            cancelButtonText: "Cancelar"
                        }).then(function (result) {
                            if (result.value) {
                                $.ajax({
                                    url: "/matricula/admision/finalizar".proto().parseURL(),
                                    type: "POST",
                                    data: {
                                        id: id
                                    },
                                    success: function () {
                                        datatable.careers.reload();
                                        toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                                    },
                                    error: function (e) {
                                        toastr.error(e.responseText, _app.constants.toastr.title.error);
                                    }
                                });
                            }
                        });
                    })
                    .on("click", ".list-students", function () {
                        var id = $(this).data("id");
                        $("#careerId").val(id);
                        datatable.students.load();
                    });
            },
            reload: function () {
                this.object.reload();
            }
        },
        students: {

            object: null,
            options: {
                serverSide: false,
                ajax: {
                    url: "/matricula/admision/carrera/alumnos/get".proto().parseURL(),
                    type: "GET",
                    dataSrc: "",
                    data: function (data) {
                        data.careerId = $("#careerId").val();
                    }
                },
                columns: [
                    {
                        data: "code",
                        title: "Código"
                    },
                    {
                        data: "name",
                        title: "Estudiante"
                    },
                    {
                        data: "curriculum",
                        title: "Plan",
                    },
                ]
            },
            load: function () {
                if (this.object != null) {
                    this.object.destroy();
                }

                this.object = $("#students-table").DataTable(this.options);

                $("#students-modal").modal("toggle");
            }
        }
    };

    var finishSwal = function (id) {
        swal({
            title: "¿En cuántos grupos desea dividirlo?",
            text: postulants + " estudiantes",
            input: "number",
            inputPlaceholder: "Grupos",
            currentProgressStep: 0,
            confirmButtonText: "Siguiente &rarr;",
            progressSteps: ["1", "2", "3"],
            showCancelButton: true,
            cancelButtonText: "Cancelar",
            inputValidator: (value) => {
                return !value && "Necesitas ingresar un número";
            },
            preConfirm: (value) => {
                return new Promise((resolve) => {
                    if (isNaN(value)) {
                        swal.showValidationError(
                            "Necesitas ingresar un número."
                        );
                    }
                    if (!(/^[1-9][0-9]+$/.test(value)) && !(/^[1-9]$/.test(value))) {
                        swal.showValidationError(
                            "Necesitas ingresar un número entero válido."
                        );
                    }
                    var number = parseInt(value);
                    if (number < 1) {
                        swal.showValidationError(
                            "Debe haber al menos 1 grupo."
                        );
                    } else if (number > 99) {
                        swal.showValidationError(
                            "Debe haber menos de 99 grupos."
                        );
                    }
                    resolve();
                });
            }
        })
    }

    var select = {
        faculty: {
            init: function () {
                $.ajax({
                    url: ("/facultades/get").proto().parseURL()
                }).done(function (data) {

                    data.items.unshift({ id: _app.constants.guid.empty, text: "Todas" });

                    $("#faculty_select").select2({
                        data: data.items,
                        minimumResultsForSearch: 10
                    });

                    select.faculty.events();

                    datatable.careers.load(null);
                });
            },
            events: function () {
                $("#faculty_select").on("change", function () {
                    var facultyId = $("#faculty_select").val();
                    console.log(facultyId);

                    if (facultyId === _app.constants.guid.empty) {
                        datatable.careers.load(null);
                    } else {
                        datatable.careers.load(facultyId);
                    }
                });
            }
        }
    }

    return {
        init: function () {
            //datatable.init();
            select.faculty.init();
        },
        reloadTable: function () {
            datatable.careers.reload();
        }
    }
}();

jQuery(document).ready(function () {
    CareerTable.init();
});