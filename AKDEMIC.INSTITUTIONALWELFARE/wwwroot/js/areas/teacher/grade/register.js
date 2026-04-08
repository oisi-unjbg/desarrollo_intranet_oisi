let datatable;
let section = $("#section").val();

let initDatatable = function () {

    let validations = function () {
        $("#form-validation").validate({
            invalidHandler: function (event, validator) {

                swal({
                    "title": "Notas no registradas",
                    "text": "Verifique que ingreso las notas de todos los alumnos",
                    "type": "error"
                });
            },
            errorPlacement: function (error, element) {
            },
            submitHandler: function (form) {
                mApp.block(".m-portlet");
                form.submit();
            }
        });
    };

    return {
        // public functions
        init: function () {
            validations();
        }
    };
}();

jQuery(document).ready(function () {
    initDatatable.init();
});

var InitApp = function () {
    var datatable = {
        students: {
            object: null,
            options: {
                responsive: true,
                processing: true,
                serverSide: false,
                filter: false,
                lengthChange: false,
                paging: false,
                pageLength: 50,
                ordering: false,
                orderMulti: false,
                columnDefs: [
                    { "orderable": false, "targets": [] }
                ],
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
                ajax: {
                    url: `/profesor/notas/registrar/getalumnos/${section}`.proto().parseURL(),
                    type: "GET",
                    dataType: "JSON"
                },
                columns: [
                    {
                        data: "code",
                        title: "Código",
                        width: 70,
                        textAlign: "center"
                    },
                    {
                        data: "student",
                        title: "Alumno"
                    },
                    {
                        data: "id",
                        title: "No rindió",
                        width: 70,
                        className: "text-center",
                        render: function (data, type, row, meta) {
                            return "<label class='m-checkbox' style='padding-left: 18px'><input data-id='" + data + "' type='checkbox' class='chck' name='grades[" + meta.row + "].NotTaken' value='true'>&nbsp;<span></span></label>";
                        }
                    },
                    {
                        data: null,
                        title: "Nota",
                        className: "text-center",
                        render: function (data, type, row, meta) {
                        var label ="";
                            if(data.status)//retirado
                            {
                                label = `<input hidden name="grades[${meta.row}].Id" value="${data.id}">
                                    <input hidden class="input-student-id" value="${data.studentId}">
                                    <div class="form-group m-form__group"> RET
                                        <input hidden tabindex="1" type="number" min="0" max="20" value="0" id="input_${data.id}" class="form-control form-control-sm text-right" name="grades[${meta.row}].Grade" required style="width:100px; font-size: 1rem; margin: auto;">
                                    </div>`;
                            }else{
                                label = `<input hidden name="grades[${meta.row}].Id" value="${data.id}">
                                    <input hidden class="input-student-id" value="${data.studentId}">
                                    <div class="form-group m-form__group">
                                        <input tabindex="1" type="number" min="0" max="20" value="0" id="input_${data.id}" class="form-control form-control-sm text-right" name="grades[${meta.row}].Grade" required style="width:100px; font-size: 1rem; margin: auto;">
                                    </div>`;
                           }
                            return label; 
                        }
                    }
                ]
            },
            init: function () {
                this.object = $("#data-table").DataTable(this.options);

                $("#data-table")
                    .on("change", ".chck", function () {
                        var id = $(this).data("id");

                        if (this.checked) {
                            $(`#input_${id}`).attr("disabled", true);
                        } else {
                            $(`#input_${id}`).removeAttr("disabled");
                        }
                    });
            },
            reload: function () {
                this.object.ajax.reload();
            }
        }
    };
    return {
        init: function () {
            datatable.students.init();
        }
    };
}();

$(function () {
    InitApp.init();

    document.getElementById("form-validation").onkeypress = function (e) {
        var key = e.charCode || e.keyCode || 0;
        if (key == 13) {
            e.preventDefault();
        }
    };
});