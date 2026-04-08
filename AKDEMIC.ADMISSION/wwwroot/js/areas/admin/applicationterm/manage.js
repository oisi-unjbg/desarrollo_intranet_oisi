var TermTable = function () {
    var lstAddes = [];
    var lstDeleteds = [];
    var lstAddCheckeds = [];
    var datatable;
    var datatable2;
    var datatable3;
    var options = {
        ajax: {
            url: `/admin/procesos-admision/gestion/${$("#ApplicationTermId").val()}/get`.proto().parseURL(),
            data: function (data) {
                delete data.columns;
                data.searchValue = $("#search").val();
                data.isAllChecked = $("#checkall").is(":checked") ? true : false;
                data.type = $("#Type").val();
            },
        },
        serverSide: false,
        pageLength: 10,
        orderable: [],
        columns: [
            {
                data: "abreviation",
                title: "Abreviación",
                width: 90
            },
            {
                data: "name",
                title: "Nombre",
                width: 150
            },
            {
                data: "resolution",
                title: "Resolución"
            },
            {
                data: "resolutionDate",
                title: "Fecha de resolución"
            },
            {
                data: "validityStart",
                title: "Inicio de validez",
                visible: false,
            },
            {
                data: "validityEnd",
                title: "Fin de validez",
                visible: false,
            },
            {
                data: null,
                title: "Tipo",
                textAlign: "center",
                render: function (row) {
                    var status = {
                        "1": { "title": "Ordinaria", "class": " m-badge--success" },
                        "2": { "title": "Extraordinaria", "class": " m-badge--metal" },
                        "0": { "title": "No Especificado", "class": " m-badge--warning" }
                    };
                    return '<span class="m-badge ' + status[row.type.toString()].class + ' m-badge--wide">' + status[row.type.toString()].title + "</span>";
                }
            },
            {
                data: null,
                sortable: false,
                filterable: false,
                render: function (row) {
                    var template = "";
                    if (row.checked) {
                        checked = 'checked="checked"';
                    } else {
                        if (lstAddCheckeds.length > 0) {
                            if (lstAddCheckeds.findIndex(x => x.admissionTypeId === row.id) === -1) {
                                checked = '';
                            } else {
                                checked = 'checked="checked"';
                            }
                        } else {
                            checked = '';
                        }
                    }

                    template += ` <span class="m-switch">
                            <label>
                                <input type="checkbox" ${checked} class="checkbox-status" data-id="${row.id}">
                                <span></span>
                            </label>
                        </span>`;
                    return template;
                }
            },
            {
                title: "Id",
                data: "id",
                visible: false,
            },
            {
                title: "Tipo",
                data: "type",
                visible: false,
            },
        ]
    };
    var getSelecteds = function () {
        $.ajax({
            type: 'GET',
            url: `/admin/procesos-admision/gestion/${$("#ApplicationTermId").val()}/getselected`.proto().parseURL(),
            processData: false,
            contentType: false,
            success: function (data) {
                $.each(data, function (ind, valu) {
                    var status = {
                        "1": { "title": "Ordinaria", "class": " m-badge--success" },
                        "2": { "title": "Extraordinaria", "class": " m-badge--metal" },
                        "0": { "title": "No Especificado", "class": " m-badge--warning" }
                    };

                    datatable2.row.add([
                        valu.id, valu.abreviation, valu.name, '<span class="m-badge ' + status[valu.type.toString()].class + ' m-badge--wide">' + status[valu.type.toString()].title + "</span>"
                    ]).draw(false);
                });
            },
            error: function (error) {
                toastr.error(error.responseText, _app.constants.toastr.title.error);
            },
            complete: function () {
                $("#btn_change").removeLoader();
            }
        });
    };
    var action = function () {
        $("#btn_change").on('click', function () {
            $(this).addLoader();
            var stateClearBtn = $("#checkall").is(":checked");
            var formData = new FormData();
            formData.append("IsCheckAll", stateClearBtn);
            for (var z = 0; z < lstAddes.length; z++) {
                formData.append(`LstToAdd[${z}]`, lstAddes[z]["admissionTypeId"]);
            }
            for (var x = 0; x < lstDeleteds.length; x++) {
                formData.append(`LstToAvoid[${x}]`, lstDeleteds[x]["admissionTypeId"]);
            }

            $.ajax({
                type: 'POST',
                url: `/admin/procesos-admision/gestion/${$("#ApplicationTermId").val()}/guardar-modalidades`.proto().parseURL(),
                processData: false,
                contentType: false,
                data: formData,
                success: function () {
                    toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                },
                error: function (error) {
                    toastr.error(error.responseText, _app.constants.toastr.title.error);
                },
                complete: function () {
                    $("#btn_change").removeLoader();
                    datatable.ajax.reload();
                }
            });
        });
    };
    function getClientSideDataTableConfiguration() {
        return {
            dom: '<"top"i>rt<"bottom"flp><"clear">',
            responsive: true,
            processing: true,
            serverSide: false,
            filter: false,
            lengthChange: true,
            ordering: true,
            orderMulti: false,
            pageLength: 10,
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
                    visible: false,
                },
                {
                    title: "Abreviación",
                    width: "10%"
                },
                {
                    title: "Nombre",
                },
                {
                    title: "Tipo",
                },
            ]
        };
    };

    var optionsFiles = {
        ajax: {
            url: "/admin/procesos-admision/archivos-cargados/get",
            type: "GET",
            data: function (data) {
                data.applicationTermId = $("#ApplicationTermId").val();
            }
        },
        columns: [
            {
                title: "Fec. Creación",
                data: "createdAt"
            },
            {
                title: "Tipo",
                data: "type"
            },
            {
                title: "Opciones",
                data: null,
                render: function (row) {
                    var tpm = `<a href="/documentos/${row.url}" target="_blank" class="btn btn-primary m-btn m-btn--icon btn-sm m-btn--icon-only"><i class="la la-download"></i></a>`;
                    return tpm;
                }
            }
        ]
    }

    var survey = {
        events: {
            pendingSurvey: function () {
                $("#btn_survey").on("click", function () {
                    swal({
                        title: "Cuestionario",
                        text: "¿Desea habilitar el cuestionario para el proceso de admisión?",
                        type: "warning",
                        showCancelButton: true,
                        confirmButtonText: "Sí",
                        confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                        cancelButtonText: "No",
                        showLoaderOnConfirm: true,
                        preConfirm: () => {
                            survey.modal.create.show();
                        },
                        allowOutsideClick: () => !swal.isLoading()
                    });
                })
            },
            init: function () {
                this.pendingSurvey();
            }
        },
        modal: {
            create: {
                object: $("#create-survey"),
                show: function () {
                    survey.modal.create.object.modal("show");
                },
                form: {
                    object: $("#create-survey-form").validate({
                        submitHandler: function (formElement, e) {
                            var applicationTermId = $("#ApplicationTermId").val();
                            var $btn = survey.modal.create.object.find("button[type='submit']");
                            $btn.addClass("m-loader m-loader--right m-loader--light").attr("disabled", true);
                            var formData = new FormData(formElement);
                            $.ajax({
                                url: `/admin/procesos-admision/gestion/${applicationTermId}/cuestionario/crear`,
                                type: "POST",
                                data: formData,
                                contentType: false,
                                processData: false
                            }).done(function () {
                                window.location.href = `/admin/procesos-admision/gestion/${applicationTermId}/cuestionario`;
                            }).fail(function (e) {
                                $btn.removeClass("m-loader m-loader--right m-loader--light").attr("disabled", false);
                                swal({
                                    type: "error",
                                    title: "Error",
                                    confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                                    confirmButtonText: "Aceptar",
                                    text: e.status === 502 ? "No hay respuesta del servidor" : e.responseText
                                });
                            })
                        }
                    })
                }
            }
        },
        init: function () {
            survey.events.init();
        }
    }

    return {
        init: function () {
            survey.init();

            datatable2 = $("#data-table2").DataTable(getClientSideDataTableConfiguration());
            datatable = $("#data-table").DataTable(options);// $("#data-table").mDatatable(options);
            datatable3 = $("#datatable-file").DataTable(optionsFiles);

            $("#search").doneTyping(function () {
                datatable.ajax.reload();
            });
            $("#Type").on("change", function () {
                datatable.ajax.reload();
            });
            $("#checkall").on('click', function () {
                datatable
                    .column(7)
                    .nodes()
                    .to$()
                    .find("input[class='checkbox-status']")
                    .prop('checked', this.checked);

                var check = datatable
                    .columns()
                    .nodes();

                var indexes = datatable2
                    .rows()
                    .indexes()
                    .filter(function (value, index) {
                        for (var j = 0; j < check[0].length; j++) {
                            if (check[9][j].innerText === datatable2.row(value).data()[0]) {
                                return true;
                            }
                        }
                        return false;
                    });

                datatable2.rows(indexes).remove().draw();

                if (this.checked) {
                    var status = {
                        "1": { "title": "Ordinaria", "class": " m-badge--success" },
                        "2": { "title": "Extraordinaria", "class": " m-badge--metal" },
                        "0": { "title": "No Especificado", "class": " m-badge--warning" }
                    };
                    for (var j = 0; j < check[0].length; j++) {
                        datatable2.row.add([
                            check[9][j].innerText, check[0][j].innerText, check[1][j].innerText, '<span class="m-badge ' + status[check[10][j].innerText].class + ' m-badge--wide">' + status[check[10][j].innerText].title + "</span>"
                        ]).draw(false);
                    }
                }

            });
            datatable.on('click', 'td', function () {
                var check = $(this).find(".checkbox-status");
                var rowIdx = datatable
                    .cell(this)
                    .index().row;
                var dataaa = datatable
                    .rows(rowIdx)
                    .nodes()
                    .to$();

                var indexes = datatable2
                    .rows()
                    .indexes()
                    .filter(function (value, index) {
                        return check.data('id') === datatable2.row(value).data()[0];
                    });

                datatable2.rows(indexes).remove().draw();

                if (check.is(":checked")) {
                    var status = {
                        "Ordinaria": { "title": "Ordinaria", "class": " m-badge--success" },
                        "Extraordinaria": { "title": "Extraordinaria", "class": " m-badge--metal" },
                        "No_Especificado": { "title": "No Especificado", "class": " m-badge--warning" }
                    };
                    datatable2.row.add([
                        check.data('id'), dataaa[0].cells[0].innerText, dataaa[0].cells[1].innerText, '<span class="m-badge ' + status[dataaa[0].cells[4].innerText.replace(" ", "_").toString()].class + ' m-badge--wide">' + status[dataaa[0].cells[4].innerText.replace(" ", "_").toString()].title + "</span>"
                    ]).draw(false);
                }
            });
            datatable.on('change', '.checkbox-status', function () {
                var avoidIndex = 0;
                var checkedIndex = 0;
                if ($(this).is(":checked")) {
                    var objectToAddWithCheck = { "admissionTypeId": $(this).data('id') };
                    lstAddCheckeds.push(objectToAddWithCheck);
                } else {
                    for (var c = 0; c < lstAddCheckeds.length; c += 1) {
                        if (lstAddCheckeds[c]["admissionTypeId"] === $(this).data('id')) {
                            checkedIndex = c;
                            break;
                        }
                    }
                    lstAddCheckeds.splice(checkedIndex, 1);
                }

                if ($("#checkall").is(":checked")) {
                    if ($(this).is(":checked") === false) {
                        var objectToAdd = { "admissionTypeId": $(this).data('id') };
                        lstDeleteds.push(objectToAdd);
                        //console.log("Evitar: " + lstDeleteds.length);
                    } else {
                        var count = 0;
                        for (var i = 0; i < lstDeleteds.length; i += 1) {
                            if (lstDeleteds[i]["admissionTypeId"] === $(this).data('id')) {
                                count = i;
                                break;
                            }
                        }
                        lstDeleteds.splice(count, 1);
                        //console.log("Evitar: " + lstDeleteds.length);     
                    }
                } else {
                    if ($(this).is(":checked")) {
                        var objectToAdd2 = { "admissionTypeId": $(this).data('id') };
                        for (var p = 0; p < lstDeleteds.length; p += 1) {
                            if (lstDeleteds[p]["admissionTypeId"] === $(this).data('id')) {
                                avoidIndex = p;
                                break;
                            }
                        }
                        lstDeleteds.splice(avoidIndex, 1);
                        lstAddes.push(objectToAdd2);
                        //console.log("A agregar: " + lstAddes.length + "....... A eliminar " + lstDeleteds.length);    

                    } else {
                        if (lstAddes.length > 0) {
                            for (var j = 0; i < lstAddes.length; j += 1) {
                                if (lstAddes[j]["admissionTypeId"] === $(this).data('id')) {
                                    avoidIndex = j;
                                    break;
                                }
                            }
                            lstAddes.splice(avoidIndex, 1);
                            //console.log("Eliminado: " + lstAddes);
                        } else {
                            var objectToAdd3 = { "admissionTypeId": $(this).data('id') };
                            lstDeleteds.push(objectToAdd3);
                        }
                    }
                }
            });
            action();
            getSelecteds();
        },
        reloadTable: function () {
            datatable.ajax.reload();
        }
    };
}();

jQuery(document).ready(function () {
    TermTable.init();
});