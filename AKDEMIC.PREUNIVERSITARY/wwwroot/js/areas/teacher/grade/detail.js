var PreuniversitaryGradeDetail = function () {
    var id = $("#Id").val();
    var gradeDetailDatatable = null;

    var validations = function () {
        gradeDetailDatatable.on('keyup', '.grade-to-evaluate', function (e) {
            
            var current = $(this).val();
            var parsed = parseInt(current, 10);
            if (!isNaN(parsed)) {
                if (parsed > 20 || parsed < 0)
                    $(this).val(0);
                else
                    $(this).val(parsed);
            } else {
                $(this).val(0);
            }
            
        });
    };
    
    var options = {
        responsive: true,
        processing: true,
        serverSide: false,
        bPaginate: false,
        ajax: {
            url: `/profesor/notas/grupo-estudiantes/${id}`.proto().parseURL(),
            dataSrc: ""
        },
        columns: [
            { title: "Alumno", data: "fullName", orderable: false },
            {
                title: "Nota",
                data: null,
                orderable: false,
                render: function (data, type, row) {
                    var tmp = "";
                    tmp += `<input style='width: 120px !important;' type='number' min="0" max="20" class="form-control m-input m-input--air m-input--pill grade-to-evaluate" data-id='${row.id}' value='${row.grade}'>`;                   
                    return tmp;
                }
            }
            
        ]
    };

    var datatable = {
        init: function () {
            if (gradeDetailDatatable === null) {
                gradeDetailDatatable = $(".grade-datatable").DataTable(options);                          
            }
            else {
                gradeDetailDatatable.ajax.reload();
            }
            validations();
        }       
    };

    var saveGrades = function () {
        $("#btnSave").on('click', function (e) {

            e.preventDefault();
            $(this).addLoader();
            var objectList = new FormData();
            var userGroups = $(".grade-to-evaluate");
            $(".grade-to-evaluate").attr('disabled', true);
            for (var i = 0; i < userGroups.length; i++) {                
                objectList.append(`ListRendered[${i}].Id`, $(userGroups[i]).data('id')); 
                objectList.append(`ListRendered[${i}].Grade`, userGroups[i].value);
            }                        
            $.ajax({
                type: 'POST',
                url: `/profesor/notas/guardar-notas`.proto().parseURL(),
                processData: false,
                contentType: false,
                data: objectList,
                success: function () {

                    toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                },
                error: function (error) {
                    toastr.error(error.responseText, _app.constants.toastr.title.error);
                },
                complete: function () {
                    $(this).removeLoader();
                }

            });           
            $(this).removeLoader();
        });
    };

    return {
        init: function () {
            datatable.init();
            saveGrades();
        }
    };
}();

$(function () {
    PreuniversitaryGradeDetail.init();
});