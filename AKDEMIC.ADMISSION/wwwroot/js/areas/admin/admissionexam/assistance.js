var InitApp = function () {
    var lstAddes = [];
    var lstDeleteds = [];
    var lstAddCheckeds = [];
    var datatable = {
        classroom: {
            object: null,
            options: {
                serverSide: true,
                filter: false,
                lengthChange: false,
                pageLength: 50,
                paging: false,
                ajax: {
                    url: `/admin/examen-admision/asistencia/${$("#Id").val()}/get`.proto().parseURL(),
                    type: "GET"
                },
                columns: [
                    {
                        title: "Sede",
                        data: "campus"
                    },
                    {
                        title: "Aula",
                        data: "classroom"
                    },
                    {
                        title: "",
                        data: null,
                        render: function (data) {
                            if (data.pictureUrl == "" || data.pictureUrl == null) {
                                return `<img src="/images/demo/user.png" style="width:100;max-width: 75px;"/>`;///images/demo/user.png
                            }
                            return `<img src="/imagenes/${data.pictureUrl}" style="width:100%;max-width: 75px;"/>`;///images/demo/user.png
                        }
                    },
                    {
                        title: "Encargado",
                        data: "teacherName",
                        sortable: false,
                        filterable: false,
                    },
                    {
                        //title: "Opciones",
                        sortable: false,
                        filterable: false,
                        data: null,
                        render: function (data) {
                            var template = "";
                            var checked = '';

                            if (data.showAssistance) {
                                if (data.checked) {
                                    checked = 'checked="checked"';
                                }
                                template += ` <span class="m-switch">
                                    <label>
                                        <input type="checkbox" ${checked} class="checkbox-status" data-id="${data.teacherId}" disabled>
                                        <span></span>
                                    </label>
                                </span>`;
                            }
                            else if (data.isPrincipal && data.isToday) {
                                if (data.checked) {
                                    checked = 'checked="checked"';
                                } else {
                                    if (lstAddCheckeds.length > 0) {
                                        if (lstAddCheckeds.findIndex(x => x.teacherId === data.teacherId) === -1) {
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
                                        <input type="checkbox" ${checked} class="checkbox-status" data-id="${data.teacherId}">
                                        <span></span>
                                    </label>
                                </span>`;
                            } else {
                                template = "---";
                            }
                            
                            return template;
                        }
                    }
                ],
                rowGroup: {
                    dataSrc: ["campus", "classroom"]
                },
                columnDefs: [
                    {
                        visible: false,
                        targets: [0, 1]
                    }
                ],
            },
            init: function () {
                datatable.classroom.object = $("#classroom_table").DataTable(datatable.classroom.options);

                $("#classroom_table").on('change', '.checkbox-status', function () {
                    var avoidIndex = 0;
                    var checkedIndex = 0;
                    if ($(this).is(":checked")) {
                        var objectToAddWithCheck = { "teacherId": $(this).data('id') };
                        lstAddCheckeds.push(objectToAddWithCheck);
                    } else {
                        for (var c = 0; c < lstAddCheckeds.length; c += 1) {
                            if (lstAddCheckeds[c]["teacherId"] === $(this).data('id')) {
                                checkedIndex = c;
                                break;
                            }
                        }
                        lstAddCheckeds.splice(checkedIndex, 1);
                    }

                    if ($("#checkall").is(":checked")) {
                        if ($(this).is(":checked") === false) {
                            var objectToAdd = { "teacherId": $(this).data('id') };
                            lstDeleteds.push(objectToAdd);
                            //console.log("Evitar: " + lstDeleteds.length);
                        } else {
                            var count = 0;
                            for (var i = 0; i < lstDeleteds.length; i += 1) {
                                if (lstDeleteds[i]["teacherId"] === $(this).data('id')) {
                                    count = i;
                                    break;
                                }
                            }
                            lstDeleteds.splice(count, 1);
                            //console.log("Evitar: " + lstDeleteds.length);     
                        }
                    } else {
                        if ($(this).is(":checked")) {
                            var objectToAdd2 = { "teacherId": $(this).data('id') };
                            for (var p = 0; p < lstDeleteds.length; p += 1) {
                                if (lstDeleteds[p]["teacherId"] === $(this).data('id')) {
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
                                    if (lstAddes[j]["teacherId"] === $(this).data('id')) {
                                        avoidIndex = j;
                                        break;
                                    }
                                }
                                lstAddes.splice(avoidIndex, 1);
                                //console.log("Eliminado: " + lstAddes);
                            } else {
                                var objectToAdd3 = { "teacherId": $(this).data('id') };
                                lstDeleteds.push(objectToAdd3);
                            }
                        }
                    }
                });
            },
            reload: function () {
                datatable.classroom.object.ajax.reload();
            }
        },
    };
    var action = function () {
        $("#btn_change").on('click', function () {
            $(this).addLoader();
            var formData = new FormData();
            for (var z = 0; z < lstAddes.length; z++) {
                formData.append(`LstToAdd[${z}]`, lstAddes[z]["teacherId"]);
            }
            for (var x = 0; x < lstDeleteds.length; x++) {
                formData.append(`LstToAvoid[${x}]`, lstDeleteds[x]["teacherId"]);
            }

            $.ajax({
                type: 'POST',
                url: `/admin/examen-admision/asistencia/${$("#Id").val()}/guardar`.proto().parseURL(),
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
                    datatable.classroom.reload();
                }
            });
        });
    };
    return {
        init: function () {
            $("#btn-pdf").click(function () {
                window.open(`/admin/examen-admision/asistencia/${$("#Id").val()}/pdf`.proto().parseURL(), "_blank");
            });
            datatable.classroom.init();
            action();
        }
    };
}();

$(function () {
    InitApp.init();
});
