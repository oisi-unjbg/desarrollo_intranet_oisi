var questioni = -1;
app.controller('ListAllQuestions', function (readParameters, $scope, $timeout, $http, $sce) {
    function shuffle(a) {
        var j, x, i;
        for (i = a.length - 1; i > 0; i--) {
            j = Math.floor(Math.random() * (i + 1));
            x = a[i];
            a[i] = a[j];
            a[j] = x;
        }
        return a;
    }
    $scope.html = function (html) {
        return $sce.trustAsHtml(html);
    };
    $scope.preview = false;
    $scope.Evaluation = [];
    $scope.constant = 1;
    $scope.listquestions = null;
    $scope.Id = readParameters.get("e");
    $scope.activeQuestionIndex = 0;
    $scope.nextPrev = function (n) {
        $scope.activeQuestionIndex = n;
    };

    $scope.questionIndex = 0;

    function getRandomArbitrary(min, max) {
        return Math.random() * (max - min) + min;
    }

    $scope.loadquestions = function () {
        $http.get("/web/Evaluations/ListQuestions", {
            params: { "e": $scope.Id, "p": true }
        }).then(function (result) {
            $scope.listquestions = result.data;
            for (var i = 0; i < $scope.listquestions.length; i++) {
                $scope.listquestions[i].vistaprevia = true;
                //imagen
                if ($scope.listquestions[i].imageRoute != null && $scope.listquestions[i].imageRoute != "") {
                    var name = $scope.listquestions[i].imageRoute.toLowerCase();
                    var lastDot = name.lastIndexOf('.');

                    var fileName = name.substring(0, lastDot);
                    var ext = name.substring(lastDot + 1);
                    $scope.listquestions[i].isImage = (ext == "tif" || ext == "jpeg" || ext == "jpg" || ext == "gif" || ext == "png");
                }
                //
                if ($scope.listquestions[i].type === "SC") {

                    for (var k = 0; k < $scope.listquestions[i].alternatives.length; k++) {

                        if ($scope.listquestions[i].alternatives[k].image != null) {
                            $scope.listquestions[i].alternatives[k].imageUrl = `${window.location.origin}/archivos/${$scope.listquestions[i].alternatives[k].image}`;
                        }
                    }
                }
                if ($scope.listquestions[i].type === "PA") {
                    $scope.listquestions[i].subquestions = [];
                    for (var k = 0; k < $scope.listquestions[i].subQuestions.length; k++) {
                        $scope.listquestions[i].subquestions.push({
                            "index": k,
                            "description": "",
                            "Answer": $scope.listquestions[i].subQuestions[k].answer,
                            "isDistractor": $scope.listquestions[i].subQuestions[k].isDistractor,
                            "selected": ""
                        });
                    }
                    $scope.listquestions[i].subquestions = shuffle($scope.listquestions[i].subquestions);
                    $scope.listquestions[i].options = [];
                    for (var k = 0; k < $scope.listquestions[i].subQuestions.length; k++)
                        $scope.listquestions[i].options.push($scope.listquestions[i].subQuestions[k].subQuestionId);
                }
                if ($scope.listquestions[i].type === "LW" || $scope.listquestions[i].type === "DT") {
                    var text = $scope.listquestions[i].description.replaceAll("&nbsp;", "");
                    $scope.listquestions[i].frags = [];
                    var indexGroups = 0;
                    var index = 0;
                    for (var k = 0; k < text.length - 3; k++) {
                        switch (text[k]) {
                            case '[':
                                if (text[k + 1] === '[' && text[k + 2] === ']' && text[k + 3] === ']') {
                                    if (index !== k)
                                        $scope.listquestions[i].frags.push({ "type": "text", "data": text.substring(index, k) });
                                    k = k + 3;
                                    index = k + 1;
                                    $scope.listquestions[i].frags.push({ "type": "group", "data": $scope.listquestions[i].groupChoices[indexGroups] });
                                    indexGroups++;
                                } break;
                            case ' ':
                                $scope.listquestions[i].frags.push({ "type": "text", "data": text.substring(index, k) });
                                index = k + 1;
                                break;
                        }
                    }
                    if (index !== text.length)
                        $scope.listquestions[i].frags.push({ "type": "text", "data": text.substring(index, text.length) });
                    if ($scope.listquestions[i].type === "DT") {
                        for (var k = 0; k < $scope.listquestions[i].frags.length; k++)
                            if ($scope.listquestions[i].frags[k].type === "group")
                                $scope.listquestions[i].frags[k].data.choice = { choiceId: "" };
                    }
                }
                if ($scope.listquestions[i].type === "DI") {
                    $scope.Resize();
                }
                if ($scope.listquestions[i].type === "IE") {
                    $scope.Resize();
                }
                if ($scope.listquestions[i].type === "CA") {
                    $scope.listquestions[i].descriptionC = $scope.listquestions[i].description.toString();
                    for (var j = 0; j < $scope.listquestions[i].variables.length; j++) {
                        $scope.listquestions[i].variables[j].value = getRandomArbitrary(Number($scope.listquestions[i].variables[j].min), Number($scope.listquestions[i].variables[j].max)).toFixed($scope.listquestions[i].count);
                        $scope.listquestions[i].descriptionC = $scope.listquestions[i].descriptionC.replace("{" + $scope.listquestions[i].variables[j].name + "}", "(" + $scope.listquestions[i].variables[j].name + "=" + $scope.listquestions[i].variables[j].value + ")");
                    }
                    for (var j = 0; j < $scope.listquestions[i].alternativesCalculated.length; j++) {
                        var exp = $scope.listquestions[i].alternativesCalculated[j].formula;
                        for (var k = 0; k < $scope.listquestions[i].variables.length; k++)
                            exp = exp.replace(new RegExp('{' + $scope.listquestions[i].variables[k].name + '}', 'g'), $scope.listquestions[i].variables[k].value);
                        exp = math.eval(exp);
                        var input = exp.toString();
                        var output = "";
                        for (var o = 0; o < input.split(" ").length; o++) {
                            var a = input.split(" ")[o];
                            try {
                                a = Number(a);
                                a = a.toFixed($scope.listquestions[i].count);
                            }
                            catch (err) { }
                            try {
                                if ($scope.listquestions[i].format === "Decimales")
                                    a = Number(a).toFixed($scope.listquestions[i].count);
                                else
                                    a = math.format(Number(a), $scope.listquestions[i].count);
                            }
                            catch (err) { }
                            if (a === "0.00")
                                output = output;
                            else if (a !== "NaN")
                                output = output + a;
                            else {
                                output = output + input.split(" ")[o];
                            }
                        }

                        $scope.listquestions[i].alternativesCalculated[j].value = output;
                        if ($scope.listquestions[i].format === "Decimales") {
                            try {
                                $scope.listquestions[i].alternativesCalculated[j].value = exp.toFixed($scope.listquestions[i].count);
                            }
                            catch (err) { }
                        }
                        else {
                            try {
                                $scope.listquestions[i].alternativesCalculated[j].value = math.format(exp, $scope.listquestions[i].count);
                            }
                            catch (err) { }
                        }
                    }
                }
                if ($scope.listquestions[i].type === "DI") {
                    for (var j = 0; j < $scope.listquestions[i].subImagens.length; j++)
                        $scope.listquestions[i].groupChoices.push({ datagroupchoices: { "subimagenid": "" } });
                }
                if ($scope.listquestions[i].type === "IE") {
                    for (var j = 0; j < $scope.listquestions[i].subInputs.length; j++)
                        $scope.listquestions[i].groupChoices.push({ datagroupchoices: { "subinputid": "" } });
                }
            }

            $http.get("/web/Evaluations/EvaluationDetailTeacher", {
                params: { "e": $scope.Id }
            }).then(function (result) {
                $scope.Evaluation = result.data;
                var inicio = $scope.Evaluation.dateBegin;
                var fin = $scope.Evaluation.dateEnd;

                var beginlocal = new Date(Date.parse(inicio));
                var datebegin = new Date(Date.UTC(beginlocal.getFullYear(), beginlocal.getMonth(), beginlocal.getDate(), beginlocal.getHours(), beginlocal.getMinutes(), beginlocal.getSeconds()));
                var endlocal = new Date(Date.parse(fin));
                var dateend = new Date(Date.UTC(endlocal.getFullYear(), endlocal.getMonth(), endlocal.getDate(), endlocal.getHours(), endlocal.getMinutes(), endlocal.getSeconds()));

                var dif = dateend.getTime() - datebegin.getTime();
                var actual1 = new Date().getTime();

                if (result.data.timePerQuestion) {

                    dif = $scope.listquestions[$scope.questionIndex].duration * 60000;

                    var tempIndex = $scope.questionIndex;

                    $('#clock').countdown(actual1 + dif).on('update.countdown', function (event) {

                        if (tempIndex != $scope.questionIndex) {
                            tempIndex = $scope.questionIndex;
                            actual1 = new Date().getTime();
                            dif = $scope.listquestions[$scope.questionIndex].duration * 60000;
                            $('#progressbar').val(0);
                            $('#clock').countdown(actual1 + dif);
                        }

                        var actual = new Date().getTime();
                        var x = ((actual - actual1) * 100) / dif;
                        if (x >= 100) {
                            return;
                        }
                        $('#progressbar').val(x);
                        var format = '%H:%M:%S';
                        $(this).html(event.strftime(format));
                    }).on('finish.countdown', function (event) {
                        if ($scope.questionIndex + 1 == $scope.listquestions.length) {
                            if (document.getElementById("btn-end").style.display === "none")
                                return;
                            $('#progressbar').val(100);
                            $(this).html('00:00:00').parent().addClass('disabled');
                            $scope.EndEvaluation($scope.Id, true);
                        }
                        else {
                            $scope.nextQuestion();

                            actual1 = new Date().getTime();
                            dif = $scope.listquestions[$scope.questionIndex].duration * 60000;
                            $('#progressbar').val(0);
                            $('#clock').countdown(actual1 + dif);
                        }
                    });
                }
                else {
                    $('#clock').countdown(actual1 + dif).on('update.countdown', function (event) {
                        var actual = new Date().getTime();
                        var x = ((actual - actual1) * 100) / dif;
                        if (x >= 100) {
                            return;
                        }
                        $('#progressbar').val(x);
                        var format = '%H:%M:%S';
                        $(this).html(event.strftime(format));
                    }).on('finish.countdown', function (event) {
                        if (document.getElementById("btn-end").style.display === "none")
                            return;
                        $('#progressbar').val(100);
                        $(this).html('00:00:00').parent().addClass('disabled');
                        $scope.EndEvaluation($scope.Id, true);
                    });
                }

                setTimeout(function () {
                    $scope.Resize();
                    $("#modal-launcher-Exam").attr("disabled", false)
                }, 50);
            }).catch(function (result) {
            });
        }).catch(function (result) {
            $scope.changePreview();
            $("#modal-launcher-Exam").attr("disabled", false)
        });
    };
    $scope.changePreview = function () {
        $scope.preview = !$scope.preview;
        if ($scope.preview) {
            $scope.activeQuestionIndex = 0;
            $scope.questionIndex = 0;
            $("#modal-launcher-Exam").attr("disabled", true)
            $scope.listquestions = null;
            $(".sections-block").css("display", "none");
            document.getElementsByName("EvaluationForm")[0].style.display = "none";
            document.getElementById("previewExam").setAttribute("style", "background-color:transparent;border-color:transparent;");
            $scope.loadquestions();
        }
        else {
            $('#clock').countdown('stop');
            $(".sections-block").css("display", "block");
            document.getElementById("previewExam").setAttribute("style", "");
            document.getElementsByName("EvaluationForm")[0].style.display = "block";
        }
    };

    $scope.DropDDT = function (event, questionId) {
        if (event.currentTarget.id.search("DDT") != -1 && event.currentTarget.id.search("DDT") != "-1")
            return;
        if (event.dataTransfer.getData("Text") == "undefined")
            return;
        if (document.getElementsByName(event.dataTransfer.getData("parent"))[0] == event.currentTarget)
            return;
        else if (event.currentTarget.innerHTML.trim() == "") {
            if (event.dataTransfer.getData("parent") != "null") {
                var dropP = document.getElementById(event.dataTransfer.getData("Text")).parentNode.getAttribute("name").split("-")[1];
                document.getElementsByName(event.dataTransfer.getData("parent"))[0].style.width = "100px";
                document.getElementsByName(event.dataTransfer.getData("parent"))[0].style.backgroundColor = "#ffecdc";
                document.getElementsByName(event.dataTransfer.getData("parent"))[0].style.display = "-webkit-inline-box";
                questioni = event.target.getAttribute("data");
                $scope.changeDDT(dropP, 0, questionId);
            }
            event.preventDefault();
            var data = event.dataTransfer.getData("Text");
            var width = event.dataTransfer.getData("Width");
            event.target.appendChild(document.getElementById(data));
            event.target.style.display = "inline";
            $(event.target).css('width', width);
            $(event.target).css('background-color', '#F1F2F2');
            $(event.target).css('border-width', '0px');

            var dropId = event.target.getAttribute("name").split("-")[1];
            var dragId = event.target.children[0].id.split("-")[3];
            questioni = event.target.getAttribute("data");
            $scope.changeDDT(dropId, dragId, questionId);
        }
    };
    $scope.DropBackDDT = function (event, questionId) {
        var data = event.dataTransfer.getData("Text");
        var element = document.getElementById(data);
        if (event.target.id != "text-preview-drag")
            return;
        if (data.search("DDT") == -1)
            return;
        if (element.parentElement == event.target)
            return;
        if (element.parentElement.parentElement == event.target)
            return;
        if (element.parentElement.parentElement.parentElement == event.target)
            return;
        if (element == null)
            return;
        if (event.dataTransfer.getData("Text") == "undefined")
            return;
        if (document.getElementsByName(event.dataTransfer.getData("parent"))[0] == event.currentTarget)
            return;

        document.getElementsByName(event.dataTransfer.getData("parent"))[0].style.width = "100px";
        document.getElementsByName(event.dataTransfer.getData("parent"))[0].style.backgroundColor = "#ffecdc";
        document.getElementsByName(event.dataTransfer.getData("parent"))[0].style.display = "-webkit-inline-box";
        questioni = element.parentNode.getAttribute("data");
        $scope.changeDDT(element.parentNode.getAttribute("name").split("-")[1], 0, questionId);
        event.target.appendChild(element);
    };
    $scope.changeDDT = function (dropId, dragId, questionId) {
        var foundquestion = $scope.listquestions.find(x => x.questionId === questionId);
        if (dragId !== 0) {
            var choiceId = $scope.listquestions[questioni].frags[dragId - 1].data.choices[0].choiceId;
            $scope.listquestions[questioni].frags[dropId - 1].data.choice = { choiceId: choiceId };
        }
        else {
            var foundoption = $scope.listquestions[questioni].elements.find(x => x.option === choiceId);
            foundoption.option = "";
            $scope.listquestions[questioni].frags[dropId - 1].data.choice.choiceId = "";
        }
    }
    $scope.changeDDI = function (dropId, dragId) {
        if (dragId !== 0) {
            var subimageId = $scope.listquestions[questioni].subImagens[dragId - 1].subImageId;
            $scope.listquestions[questioni].groupChoices[dropId - 1].datagroupchoices = { "subimagenid": subimageId };
        }
        else
            $scope.listquestions[questioni].groupChoices[dropId - 1].datagroupchoices = { "subimagenid": "" };
    }
    $scope.AutoSize = function (width) {
        for (var i = 0; i < $scope.listquestions.length; i++) {
            if ($scope.listquestions[i].type === "DI") {
                $scope.constant = width / $scope.listquestions[i].w;
                $scope.$apply();
                continue;
            }

            if ($scope.listquestions[i].type === "IE") {
                $scope.constant = width / $scope.listquestions[i].w;
                $scope.$apply();
                continue;
            }
        }


    }
    var estado = false;
    $scope.Resize = function () {
        if (estado) {
            return;
        }
        var element = document.getElementById("preview");
        if (typeof (element) === 'undefined' || element === null) {
            $timeout($scope.Resize, 250);
        }
        if (element != null) {
            var width = element.getBoundingClientRect().width;
            $scope.AutoSize(width);
            estado = true;
        }
    };
    $scope.AnswersEnExam = [];
    $scope.addedOptions = [];
    $scope.addOptionToAnswer = function (questionId, anwsId) {
        var foundquestion = $scope.listquestions.find(x => x.questionId === questionId);
        var foundAnsw = foundquestion.alternatives.find(x => x.alternativeId == anwsId);

        $scope.AddIndexChecked(questionId, anwsId);
        //if (foundquestion.alternativesNegativePercentage > 0) {
        //    $scope.AddIndexChecked(questionId, anwsId);
        //} else {
        //    var addedoptions = $scope.addedOptions.filter(x => x.questionId === questionId);
        //    if (addedoptions== undefined || addedoptions.length < foundquestion.validAlternatives) {
        //        $scope.AddIndexChecked(questionId, anwsId);
        //    } else {
        //        foundAnsw.isChecked = false;
        //        $scope.AddIndexChecked(questionId, anwsId);
        //    }
        //}
    };

    $scope.AddIndexChecked = function (questionId, anwsId) {
        var found = $scope.addedOptions.find(x => x.questionId === questionId && x.answerId == anwsId);
        var foundquestion = $scope.listquestions.find(x => x.questionId === questionId);
        var foundAnsw = foundquestion.alternatives.find(x => x.alternativeId == anwsId)

        if (foundAnsw.isChecked == undefined || foundAnsw.isChecked) {
            // Element was not found, add it.
            if (found == undefined) {
                foundAnsw.isChecked = true;
                $scope.addedOptions.push({
                    "questionId": questionId,
                    "answerId": anwsId,
                });
            }
        } else {
            if (found != undefined) {
                foundAnsw.isChecked = false;
                $scope.addedOptions = $scope.addedOptions.filter(x => x.answerId != anwsId)
                //$scope.addedOptions.splice(found, 1);
            }
        }
        //$scope.$apply();
    };
    $scope.addOptionToAnswerChecked = function (questionId, anwsId, checked) {
        var found = $scope.addedOptions.find(x => x.questionId === questionId && x.answerId == anwsId);
        //verificar que no exista en el array
        if (checked) {
            //var found = jQuery.inArray([questionId, anwsId], $scope.addedOptions);
            if (found != undefined) {
                // Element was found, remove it.
                $scope.addedOptions.splice(found, 1);
            } else {
                // Element was not found, add it.
                $scope.addedOptions.push({
                    "questionId": questionId,
                    "answerId": anwsId,
                });
            }
        }
    };
    $scope.swallalert = function (result) {
        var title = "";
        var body = "";
        if (result.title != undefined && result.title != "") {
            title = result.title;
        } else {
            title = "Error"
        }
        if (result.body != undefined && result.body != "") {
            body = result.body;
        } else {
            body = "Ha ocurrido un error en el servidor"
        }
        swal({
            title: title,
            text: body,
            type: "success",
            confirmButtonColor: "#0072B1",
            confirmButtonText: "Ok",
            showCancelButton: false,
            closeOnConfirm: false
        }, function (confirmation) {
            if (confirmation) {
                if (result.url != "")
                    window.location.href = result.url;
                else {
                    for (var i = 0; i < $scope.listquestions.length; i++) {
                        $scope.listquestions[i].vistaprevia = false;
                        $scope.listquestions[i].feedback = result.feedback[i];
                        $scope.listquestions[i].resultado = result.puntajes[i];
                    }
                    document.getElementById("btn-end").style.display = "none";
                    document.getElementById("note").textContent = result.puntaje;
                }
                var loader = document.getElementById("loader");
                loader.style.display = "none";
            }
        });
    }
    $scope.getAnswers = function () {
        for (var i = 0; i < $scope.listquestions.length; i++) {
            $scope.SaveProgressToEnd($scope.listquestions[i].questionId);
        }
    };
    $scope.EndEvaluation = function (EvaluationId, mode) {
        $('#clock').countdown('stop');
        if (EvaluationId === null)
            EvaluationId = $scope.EvaluationId;
        try {
            var loader = document.getElementById("loader");
            loader.style.height = loader.parentNode.getBoundingClientRect().height + "px";
            loader.style.width = "100%";
            loader.style.marginTop = "-" + loader.parentNode.getBoundingClientRect().height + "px";
            loader.style.display = "block";
            document.getElementById("sendeva").disabled = true;
        }
        catch (err) {
        }
        var loader = document.getElementById("loader");
        loader.style.height = loader.parentNode.getBoundingClientRect().height + "px";
        loader.style.width = "100%";
        loader.style.display = "block";
        $scope.AnswersEnExam = [];
        $scope.getAnswers();

        var _data = {
            datavm: {
                e: EvaluationId,
                r: $("#resolutionId").val(),
                mode: mode,
                data: $scope.AnswersEnExam,
            }
        };
        //$.ajax({
        $http({
            method: 'POST',
            url: '/web/Evaluations/EndEvaluation',
            data: _app.functions.toFormData(_data),
            headers: { 'Content-Type': undefined }
        }).then(function (result) {
            if (result.data.url != "") {
                $scope.swallalert(result.data);
                window.location.href = result.data.url;
            }
            else {
                for (var i = 0; i < $scope.listquestions.length; i++) {
                    $scope.listquestions[i].vistaprevia = false;
                    $scope.listquestions[i].feedback = result.data.feedback;
                    $scope.listquestions[i].resultado = result.data.puntajes[i];
                }
                document.getElementById("btn-end").style.display = "none";
                document.getElementById("note").textContent = result.data.puntaje;
            }
            var loader = document.getElementById("loader");
            loader.style.display = "none";
        }).catch(function (result) {
            var loader = document.getElementById("loader");
            loader.style.display = "none";
            swal({
                title: result.data.title,
                text: result.data.body,
                type: "error",
                showCancelButton: true,
                confirmButtonColor: "#EF5350",
                confirmButtonText: "Ok",
                cancelButtonText: result.data.cancel,
                closeOnConfirm: true
            });
        });
    };
    if (window.location.pathname.split("/")[3].toLowerCase() === "index") {
        $scope.end = false;
        $http.get("/web/Evaluations/ListQuestions", {
            params: { "e": $scope.Id }
        }).then(function (result) {
            $scope.listquestions = result.data;
            for (var i = 0; i < $scope.listquestions.length; i++) {
                $scope.listquestions[i].vistaprevia = true;

                if ($scope.listquestions[i].imageRoute != null && $scope.listquestions[i].imageRoute != "") {
                    var name = $scope.listquestions[i].imageRoute.toLowerCase();
                    var lastDot = name.lastIndexOf('.');

                    var fileName = name.substring(0, lastDot);
                    var ext = name.substring(lastDot + 1);
                    $scope.listquestions[i].isImage = (ext == "tif" || ext == "jpeg" || ext == "jpg" || ext == "gif" || ext == "png");
                }
                if ($scope.listquestions[i].type === "SC") {

                    for (var k = 0; k < $scope.listquestions[i].alternatives.length; k++) {

                        if ($scope.listquestions[i].alternatives[k].image != null) {
                            $scope.listquestions[i].alternatives[k].imageUrl = `${window.location.origin}/archivos/${$scope.listquestions[i].alternatives[k].image}`;
                        }
                    }
                }
                if ($scope.listquestions[i].type === "PA") {
                    $scope.listquestions[i].subquestions = [];
                    for (var k = 0; k < $scope.listquestions[i].subQuestions.length; k++) {
                        $scope.listquestions[i].subquestions.push({
                            "index": k,
                            "description": "",
                            "Answer": $scope.listquestions[i].subQuestions[k].answer,
                            "selected": "",
                            "isDistractor": $scope.listquestions[i].subQuestions[k].isDistractor
                        });
                    }
                    $scope.listquestions[i].subquestions = shuffle($scope.listquestions[i].subquestions);
                    $scope.listquestions[i].options = [];
                    for (var k = 0; k < $scope.listquestions[i].subQuestions.length; k++) {
                        $scope.listquestions[i].options.push($scope.listquestions[i].subQuestions[k].subQuestionId);
                    }
                }
                if ($scope.listquestions[i].type === "LW" || $scope.listquestions[i].type === "DT") {
                    var text = $scope.listquestions[i].description.replaceAll("&nbsp;", "");;
                    $scope.listquestions[i].frags = [];
                    var indexGroups = 0;
                    var index = 0;
                    for (var k = 0; k < text.length - 3; k++) {
                        switch (text[k]) {
                            case '[':
                                if (text[k + 1] === '[' && text[k + 2] === ']' && text[k + 3] === ']') {
                                    if (index != k)
                                        $scope.listquestions[i].frags.push({ "type": "text", "data": text.substring(index, k) });
                                    k = k + 3;
                                    index = k + 1;
                                    $scope.listquestions[i].frags.push({ "type": "group", "data": $scope.listquestions[i].groupChoices[indexGroups] });
                                    indexGroups++;
                                } break;
                            case ' ':
                                $scope.listquestions[i].frags.push({ "type": "text", "data": text.substring(index, k) });
                                index = k + 1;
                                break;
                        }
                    }
                    if (index != text.length)
                        $scope.listquestions[i].frags.push({ "type": "text", "data": text.substring(index, text.length) });
                    if ($scope.listquestions[i].type === "DT") {
                        for (var k = 0; k < $scope.listquestions[i].frags.length; k++)
                            if ($scope.listquestions[i].frags[k].type === "group")
                                $scope.listquestions[i].frags[k].data.choice = { choiceId: "" };
                    }
                }
                if ($scope.listquestions[i].type === "DI") {
                    $scope.Resize();
                }
                if ($scope.listquestions[i].type === "IE") {
                    $scope.Resize();
                }
                if ($scope.listquestions[i].type === "CA") {
                    $scope.listquestions[i].descriptionC = $scope.listquestions[i].description.toString();
                    for (var j = 0; j < $scope.listquestions[i].variables.length; j++) {
                        $scope.listquestions[i].variables[j].value = getRandomArbitrary(Number($scope.listquestions[i].variables[j].min), Number($scope.listquestions[i].variables[j].max)).toFixed($scope.listquestions[i].count);
                        $scope.listquestions[i].descriptionC = $scope.listquestions[i].descriptionC.replace("{" + $scope.listquestions[i].variables[j].name + "}", "(" + $scope.listquestions[i].variables[j].name + "=" + $scope.listquestions[i].variables[j].value + ")");
                    }
                    for (var j = 0; j < $scope.listquestions[i].alternativesCalculated.length; j++) {
                        var exp = $scope.listquestions[i].alternativesCalculated[j].formula;
                        for (var k = 0; k < $scope.listquestions[i].variables.length; k++) {
                            exp = exp.replace(new RegExp('{' + $scope.listquestions[i].variables[k].name + '}', 'g'), $scope.listquestions[i].variables[k].value);
                        }
                        exp = math.eval(exp);
                        if ($scope.listquestions[i].format === "Decimales") {
                            try {
                                $scope.listquestions[i].alternativesCalculated[j].value = math.format(exp, $scope.listquestions[i].count);
                            }
                            catch (err) { }
                            try {
                                $scope.listquestions[i].alternativesCalculated[j].value = exp.toFixed($scope.listquestions[i].count);
                            }
                            catch (err) { }
                        }
                        else {
                            try {
                                $scope.listquestions[i].alternativesCalculated[j].value = math.format(exp, $scope.listquestions[i].count);
                            }
                            catch (err) { }
                        }

                    }
                }
            }
            for (var i = 0; i < $scope.listquestions.length; i++) {
                if ($scope.listquestions[i].type === "DI")
                    for (var j = 0; j < $scope.listquestions[i].subImagens.length; j++)
                        $scope.listquestions[i].groupChoices.push({ datagroupchoices: { "subimagenid": "" } });
                //if ($scope.listquestions[i].type === "IE")
                //    for (var j = 0; j < $scope.listquestions[i].subInputs.length; j++)
                //        $scope.listquestions[i].groupChoices.push({ datagroupchoices: { "subinputid": "" } });
            }

            for (var k = 0; k < $scope.listquestions.length; k++)
                $scope.listquestions[k].detail = result.data.filter(obj => { return obj.questionId === $scope.listquestions[k].questionId })[0];
            var cont = 0;
            for (var k = 0; k < $scope.listquestions.length; k++) {
                if ($scope.listquestions[k].type == "LW") {
                    for (var j = 0; j < $scope.listquestions[k].frags.length; j++) {
                        if ($scope.listquestions[k].frags[j].type == "group") {
                            if ($scope.listquestions[k].frags[j].data != undefined)
                                for (var o = 0; o < $scope.listquestions[k].frags[j].data.choices.length; o++) {
                                    if ($scope.listquestions[k].elements != null && $scope.listquestions[k].elements != undefined && $scope.listquestions[k].elements[cont] != null && $scope.listquestions[k].elements[cont] != undefined) {
                                        if ($scope.listquestions[k].frags[j].data.choices[o].choiceId == $scope.listquestions[k].elements[cont].option) {
                                            $scope.listquestions[k].frags[j].data.choices[o].selected = true;
                                            $scope.listquestions[k].frags[j].choiceId = $scope.listquestions[k].elements[cont].option;
                                        } else {
                                            $scope.listquestions[k].frags[j].data.choices[o].selected = false;
                                        }
                                    }
                                }
                            cont++;
                        }
                    }
                }
            }
            cont = 0;
            for (var k = 0; k < $scope.listquestions.length; k++) {
                if ($scope.listquestions[k].type == "DT") {
                    for (var j = 0; j < $scope.listquestions[k].frags.length; j++) {
                        if ($scope.listquestions[k].frags[j].type == "group") {
                            if ($scope.listquestions[k].elements != null) {
                                if ($scope.listquestions[k].frags[j].data.choices[0].choiceId == $scope.listquestions[k].elements[cont].option) {
                                    $scope.listquestions[k].frags[j].data.choice = $scope.listquestions[k].frags[j].data.choices[0];
                                    $scope.listquestions[k].frags[j].data.choices[0].choiceId = $scope.listquestions[k].elements[cont].option
                                    $scope.listquestions[k].frags[j].choiceId = $scope.listquestions[k].elements[cont].option;
                                } else {
                                    $scope.listquestions[k].frags[j].data.showChoice = true;
                                }
                                cont++;
                            }
                        }
                    }
                }
            }
            for (var k = 0; k < $scope.listquestions.length; k++) {
                if ($scope.listquestions[k].type == "PA") {
                    for (var o = 0; o < $scope.listquestions[k].subquestions.length; o++) {
                        if ($scope.listquestions[k].elements != null) {
                            $scope.listquestions[k].subquestions[o].selected = $scope.listquestions[k].elements[o].option;
                        }
                    }
                }
                if ($scope.listquestions[k].type == "MC" || $scope.listquestions[k].type == "SC" || $scope.listquestions[k].type == "TF") {
                    for (var o = 0; o < $scope.listquestions[k].alternatives.length; o++) {
                        if ($scope.listquestions[k].elements != null) {
                            var counter = $scope.listquestions[k].elements.filter(f => f.option == $scope.listquestions[k].alternatives[o].alternativeId);
                            if (counter.length > 0) {
                                $scope.listquestions[k].alternatives[o].isChecked = true;
                            }
                        }
                    }
                }
                if ($scope.listquestions[k].type === "DI") {
                    if ($scope.listquestions[k].elements != null) {
                        for (var o = 0; o < $scope.listquestions[k].elements.length; o++) {
                            if ($scope.listquestions[k].elements[o].option != "" && $scope.listquestions[k].elements[o].option != "-") {
                                $scope.listquestions[k].elements[o].src = $scope.listquestions[k].subImagens.filter(obj => { return obj.subImageId === $scope.listquestions[k].elements[o].option })[0].imageRoute;
                            }
                        }
                    }
                }
            }

            $http.get("/web/Evaluations/ListAnswersExam", {
                params: { "r": $("#resolutionId").val(), "m": true }
            }).then(function (result) {
                for (var k = 0; k < $scope.listquestions.length; k++) {
                    var detail = result.data.filter(obj => { return obj.questionId === $scope.listquestions[k].questionId })[0];

                    if ($scope.listquestions[k].type == "TF") {
                        if (detail != undefined && detail != null) {
                            $scope.listquestions[k].option = detail.option;
                        }
                        for (var o = 0; o < $scope.listquestions[k].alternatives.length; o++) {
                            if (detail != undefined && detail != null) {
                                if ($scope.listquestions[k].alternatives[o].alternativeId == detail.option) {
                                    $scope.listquestions[k].alternatives[o].innerchecked = true;
                                    $scope.InitRadioAlternatives($scope.listquestions[k].questionId, $scope.listquestions[k].alternatives[o].alternativeId);
                                }
                            }
                        }
                    }
                    if ($scope.listquestions[k].type == "SC") {
                        if (detail != undefined && detail != null) {
                            $scope.listquestions[k].option = detail.option;
                        }
                        for (var o = 0; o < $scope.listquestions[k].alternatives.length; o++) {
                            if (detail != undefined && detail != null) {
                                if ($scope.listquestions[k].alternatives[o].alternativeId == detail.option) {
                                    $scope.listquestions[k].alternatives[o].innerchecked = true;
                                    $scope.InitRadioAlternatives($scope.listquestions[k].questionId, $scope.listquestions[k].alternatives[o].alternativeId);
                                }
                            }
                        }
                    }
                    if ($scope.listquestions[k].type == "MC") {
                        if (detail != undefined && detail != null) {
                            for (var o = 0; o < $scope.listquestions[k].alternatives.length; o++) {
                                var counter = detail.elements.filter(f => f.option == $scope.listquestions[k].alternatives[o].alternativeId);
                                if (counter.length > 0) {
                                    $scope.listquestions[k].alternatives[o].isChecked = true;
                                    $scope.addOptionToAnswer($scope.listquestions[k].questionId, $scope.listquestions[k].alternatives[o].alternativeId);
                                }
                            }
                        }
                    }
                    //
                    if ($scope.listquestions[k].type == "PA") {
                        if (detail != undefined && detail != null) {
                            if (detail != undefined && detail != null && detail.elements != null && detail.elements.length > 0) {
                                for (var o = 0; o < $scope.listquestions[k].subquestions.length; o++) {
                                    var counter = detail.elements.filter(f => f.index == $scope.listquestions[k].subquestions[o].index);
                                    if (counter.length > 0) {
                                        $scope.listquestions[k].subquestions[o].selected = counter[0].option;
                                    }
                                }
                            }
                        }
                    }
                    if ($scope.listquestions[k].type == "NU") {
                        if (detail != undefined && detail != null) {
                            $scope.listquestions[k].answer = detail.num;
                        }
                    }
                    //
                    if ($scope.listquestions[k].type == "LW") {
                        for (var j = 0; j < $scope.listquestions[k].frags.length; j++) {
                            if ($scope.listquestions[k].frags[j].type == "group") {
                                if (detail != undefined && detail != null && detail.elements != null && detail.elements.length > 0) {
                                    $scope.listquestions[k].frags[j].choiceId = detail.elements[$scope.listquestions[k].frags[j].data.group].option;
                                }
                            }
                        }
                    }

                    if ($scope.listquestions[k].type == "CA") {

                        if (detail != undefined && detail != null && detail.elements != null && detail.elements != undefined && detail.elements[cont] != undefined && detail.elements[cont] != null) {

                            $scope.listquestions[k].option = detail.option;
                            for (var o = 0; o < $scope.listquestions[k].alternativesCalculated.length; o++) {
                                if (detail != undefined && detail != null) {
                                    if ($scope.listquestions[k].alternativesCalculated[o].alternativeCalculatedId == detail.option) {
                                        $scope.listquestions[k].alternativesCalculated[o].innerchecked = true;
                                    }
                                }
                            }

                            for (var j = 0; j < $scope.listquestions[k].alternativesCalculated.length; j++) {
                                var exp = $scope.listquestions[k].alternativesCalculated[j].formula;
                                for (var i = 0; i < $scope.listquestions[k].variables.length; i++) {
                                    if (detail.elements[i] != undefined) {
                                        $scope.listquestions[k].variables[i].value = detail.elements[i].option;
                                        exp = exp.replace(new RegExp('{' + $scope.listquestions[k].variables[i].name + '}', 'g'), detail.elements[i].option);
                                    }
                                }
                                exp = math.eval(exp);
                                if ($scope.listquestions[k].format == "Decimales") {
                                    try {
                                        $scope.listquestions[k].alternativesCalculated[j].value = math.format(exp, $scope.listquestions[k].count);
                                    }
                                    catch (err) { }
                                    try {
                                        $scope.listquestions[k].alternativesCalculated[j].value = exp.toFixed($scope.listquestions[k].count);
                                    }
                                    catch (err) { }
                                }
                                else {
                                    try {
                                        $scope.listquestions[k].alternativesCalculated[j].value = math.format(exp, $scope.listquestions[k].count);
                                    }
                                    catch (err) { }
                                }
                            }

                            $scope.listquestions[k].descriptionC = $scope.listquestions[k].description.toString();
                            for (var j = 0; j < $scope.listquestions[k].variables.length; j++) {
                                $scope.listquestions[k].descriptionC = $scope.listquestions[k].descriptionC.replace("{" + $scope.listquestions[k].variables[j].name + "}", "(" + $scope.listquestions[k].variables[j].name + "=" + $scope.listquestions[k].variables[j].value + ")");
                            }
                        }


                    }
                    if ($scope.listquestions[k].type == "EN") {
                        if (detail != undefined && detail != null) {
                            $scope.listquestions[k].essay = detail.text;

                            console.log(detail.elements);


                            $scope.listquestions[k].fileVal = "saved";
                            let text = "";
                            for (let i = 0; i < detail.elements.length; i++) {
                                if (i > 0) {
                                    text = text + " \n ";
                                }
                                text = text + detail.elements[i].option.split("\\").pop().split("/").pop();
                            }
                            $(".small-" + k).text(text);
                        }
                    }
                }

                $scope.apply;
            }).catch(function (result) {
            });

            setTimeout(function () {
                $scope.Resize();
            }, 50);
            $("html").css("pointer-events", "auto");
            $http.get("/web/Evaluations/EvaluationDetail", {
                params: { "e": $scope.Id, "r": $("#resolutionId").val() }
            }).then(function (result) {
                $scope.Evaluation = result.data;
                var inicio = $scope.Evaluation.dateBegin;
                var fin = $scope.Evaluation.dateEnd;

                var beginlocal = new Date(Date.parse(inicio));
                var datebegin = new Date(Date.UTC(beginlocal.getFullYear(), beginlocal.getMonth(), beginlocal.getDate(), beginlocal.getHours(), beginlocal.getMinutes(), beginlocal.getSeconds()));
                var endlocal = new Date(Date.parse(fin));
                var dateend = new Date(Date.UTC(endlocal.getFullYear(), endlocal.getMonth(), endlocal.getDate(), endlocal.getHours(), endlocal.getMinutes(), endlocal.getSeconds()));

                var actual = new Date().getTime();
                var dif = dateend.getTime() - actual;

                if (result.data.timePerQuestion) {

                    dif = $scope.listquestions[$scope.questionIndex].duration * 60000;

                    var tempIndex = $scope.questionIndex;

                    $('#clock').countdown(actual + dif).on('update.countdown', function (event) {

                        if (tempIndex != $scope.questionIndex) {
                            tempIndex = $scope.questionIndex;
                            actual = new Date().getTime();
                            dif = $scope.listquestions[$scope.questionIndex].duration * 60000;
                            $('#progressbar').val(0);
                            $('#clock').countdown(actual + dif);
                        }

                        var actual1 = new Date().getTime();
                        var x = ((actual1 - actual) * 100) / dif;
                        if (x >= 100) {
                            return;
                        }
                        $('#progressbar').val(x);
                        var format = '%H:%M:%S';
                        $(this).html(event.strftime(format));
                    }).on('finish.countdown', function (event) {
                        if ($scope.questionIndex + 1 == $scope.listquestions.length) {
                            $(this).html('00:00:00').parent().addClass('disabled');
                            $('#progressbar').val(100);
                            $scope.EndEvaluationStd($scope.Evaluation.examId, true);
                        }
                        else {
                            $scope.nextQuestion();

                            actual = new Date().getTime();
                            dif = $scope.listquestions[$scope.questionIndex].duration * 60000;
                            $('#progressbar').val(0);
                            $('#clock').countdown(actual + dif);
                        }
                    });
                }
                else {

                    $('#clock').countdown(actual + dif).on('update.countdown', function (event) {
                        var actualincountdown = new Date().getTime();
                        var x = ((actualincountdown - actual) * 100) / dif;
                        $('#progressbar').val(x + result.data.percentage);
                        $(this).html(event.strftime('%H:%M:%S'));
                        if (event.strftime('%H:%M:%S') == '00:05:00') {
                            swal({
                                title: result.data.title,
                                text: result.data.text,
                                type: "info",
                                showCancelButton: false,
                                confirmButtonColor: "#0072B1",
                                confirmButtonText: result.data.buttonOk,
                                closeOnConfirm: true
                            }, function () {

                            });
                        }
                    }).on('finish.countdown', function (event) {
                        $(this).html('00:00:00').parent().addClass('disabled');
                        $('#progressbar').val(100);
                        $scope.EndEvaluationStd($scope.Evaluation.examId, true);
                    });
                }
            }).catch(function (result) {
            });
        }).catch(function (result) {
            $scope.listquestions = null;
            $("html").css("pointer-events", "auto");
        });
        window.onload = onLoad();
        function onLoad() {
            if (window.IsDuplicate()) {
                swal({
                    title: "Error",
                    text: "Tienes el exámen en otra pestaña",
                    type: "warning",
                    showCancelButton: false,
                    confirmButtonColor: "#DD6B55",
                    confirmButtonText: "Ok",
                    cancelButtonText: "Cancelar",
                    closeOnConfirm: false,
                    showLoaderOnConfirm: true,
                    allowOutsideClick: false,
                }, function (isconfirm) {
                    if (isconfirm) {
                        window.onbeforeunload = undefined;
                        window.onunload = undefined;
                        window.close();
                        window.location.href = "/";
                    }
                });
            }
        }
    }

    $scope.beforeEndEvaluationStd = function (text, title, ok, cancel) {
        swal({
            title: title,
            text: text,
            type: "warning",
            showCancelButton: true,
            confirmButtonColor: "#DD6B55",
            confirmButtonText: ok,
            cancelButtonText: cancel,
            closeOnConfirm: false,
            showLoaderOnConfirm: true
        },
            function (isconfirm) {
                if (isconfirm) {
                    setTimeout(() => {
                        $scope.EndEvaluationStd($scope.Evaluation.examId, true);
                    }, 2000);
                }
            });
    };

    $scope.EndEvaluationStd = function (EvaluationId, mode) {
        if ($scope.end) return;
        if (mode == true) {
            $('#clock').countdown('stop');
        }
        if (EvaluationId === null)
            EvaluationId = $scope.Evaluation.examId;
        var loader = document.getElementById("loader");
        loader.style.height = loader.parentNode.getBoundingClientRect().height + "px";
        loader.style.width = "100%";
        loader.style.display = "block";
        $scope.AnswersEnExam = [];
        $scope.getAnswers();

        var _data = {
            datavm: {
                e: $scope.Evaluation.examId,
                data: $scope.AnswersEnExam,
                r: $("#resolutionId").val(),
                mode: mode
            }
        };

        var files = document.getElementsByClassName("imgInp");
        var hasFiles = false;
        $.each(files, function (index, value) {
            if (value.files[0] != undefined && value.files[0] != null) {
                hasFiles = true;
            }
        });
        if (hasFiles) {
            $(".showSweetAlert > p").html('<div id="loading"><div id="myProgress"><div id="myBar">0%</div></div></div>');
            if (document.getElementById('loading') != null && document.getElementById('loading') != undefined)
                document.getElementById('loading').style.display = 'block';
        }
        $.ajax({
            xhr: function () {
                var xhr = new window.XMLHttpRequest();
                xhr.upload.addEventListener("progress", function (evt) {
                    if (evt.lengthComputable) {
                        var percentComplete = ((evt.loaded / evt.total) * 100).toFixed(1);
                        var files = document.getElementsByClassName("imgInp");
                        var hasFiles = false;
                        $.each(files, function (index, value) {
                            if (value.files[0] != undefined && value.files[0] != null) {
                                hasFiles = true;
                            }
                        });

                        if (hasFiles) {
                            if (document.getElementById('myBar') != null && document.getElementById('myBar') != undefined) {
                                document.getElementById('myBar').style.width = percentComplete + "%";
                                document.getElementById('myBar').innerHTML = percentComplete + "%";
                            }
                        }
                    }
                }, false);
                return xhr;
            },
            type: 'POST',
            url: '/web/Evaluations/EndEvaluation',
            data: _app.functions.toFormData(_data),
            contentType: false,
            cache: false,
            processData: false,
            beforeSend: function () {
            },
            success: function (result) {
                swal({
                    title: result.title,
                    text: result.body,
                    type: "success",
                    confirmButtonColor: "#66BB6A",
                    confirmButtonText: "Ok",
                    closeOnConfirm: true
                }, function (confirmation) {
                    if (mode) {
                        if (confirmation) {
                            setTimeout(function () {
                                $scope.end = true;
                                window.onbeforeunload = undefined;
                                window.onunload = undefined;
                                window.location.href = result.url;
                            }, 50);
                        }
                        else {
                            var loader = document.getElementById("loader");
                            loader.style.display = "none";
                        }
                    } else {
                        var loader = document.getElementById("loader");
                        loader.style.display = "none";
                    }

                });
            },
            error: function (result) {
                var files = document.getElementsByClassName("imgInp");
                var hasFiles = false;
                $.each(files, function (index, value) {
                    if (value.files[0] != undefined && value.files[0] != null) {
                        hasFiles = true;
                    }
                });
                if (hasFiles) {
                    if (document.getElementById('myBar') != null && document.getElementById('myBar') != undefined && document.getElementById('loading') != null && document.getElementById('loading') != undefined) {
                        document.getElementById('loading').style.display = 'none';
                        document.getElementById('myBar').style.width = '0%';
                    }
                }

                var loader = document.getElementById("loader");
                loader.style.display = "none";
                var title = "";
                var body = "";
                if (result.responseJSON.title != undefined && result.responseJSON.title != "") {
                    title = result.responseJSON.title;
                } else {
                    title = "Error"
                }
                if (result.responseJSON.body != undefined && result.responseJSON.body != "") {
                    body = result.responseJSON.body;
                } else {
                    body = "Ha ocurrido un error en el servidor"
                }
                swal({
                    title: title,
                    text: body,
                    type: "error",
                    showCancelButton: (result.responseJSON.url != undefined && result.responseJSON.url != "") ? false : true,
                    cancelButtonText: (result.responseJSON.cancel != undefined && result.responseJSON.cancel != "") ? "" : result.responseJSON.cancel,
                    confirmButtonColor: "#EF5350",
                    confirmButtonText: "Ok",
                    closeOnConfirm: true
                }, function (confirmation) {
                    if (confirmation) {
                        if (result.responseJSON.url != undefined && result.responseJSON.url != "") {
                            setTimeout(function () {
                                $scope.end = true;
                                window.onbeforeunload = undefined;
                                window.onunload = undefined;
                                window.location.href = result.responseJSON.url;
                            }, 50);
                        }
                    }
                });
            },
            complete: function () {
                var files = document.getElementsByClassName("imgInp");
                var hasFiles = false;
                $.each(files, function (index, value) {
                    if (value.files[0] != undefined && value.files[0] != null) {
                        hasFiles = true;
                    }
                });
                if (hasFiles) {
                    $("#bar").css({ width: 0 + "%" });
                    $("#label").html(0 + "%");
                    $("#progress").hide();
                }
            }
        });
    };
    $scope.DownloadFile = function (url) {
        if ($scope.hasPreview(url))
            $scope.previewFile(url);
        else
            window.open(url);
    };

    $scope.hasPreview = function (url) {
        if (url.toLowerCase().endsWith(".ppt") || url.toLowerCase().endsWith(".pptx"))
            return true;
        if (url.toLowerCase().endsWith(".doc") || url.toLowerCase().endsWith(".docx"))
            return true;
        if (url.toLowerCase().endsWith(".xls") || url.toLowerCase().endsWith(".xlsx"))
            return true;
        if (url.toLowerCase().includes(".pdf"))
            return true;
        return false;
    };

    $scope.previewFile = function (url) {

        document.getElementById("pdfViewer").style.display = "none";
        document.getElementById("officeViewer").style.display = "none";

        var extension = url.split('.').slice(-1)[0].toLowerCase();
        var source = `${window.location.origin}${url}`;

        if (extension == "pdf") {
            var viewer = document.getElementById("pdfViewer");
            viewer.style.display = "block";
            viewer.setAttribute("src", "");
            viewer.setAttribute("src", source);
        }
        else {
            var viewer = document.getElementById("officeViewer");
            viewer.style.display = "block";
            viewer.setAttribute("src", "https://view.officeapps.live.com/op/embed.aspx?src=" + `${window.location.origin}${url}`);
        }

        $("#qualification").modal("show");
    };

    $(".question-list").on("change", ".imgInp", function (e) {
        var position = $(this).siblings(".list-position").val();
        if (e.target.files.length == 0) {
            $scope.listquestions[position].fileVal == '';
            $(".small-" + position).text('');
        }
        else {
            $scope.listquestions[position].fileVal = e.target.files;
            let text = "";
            for (let i = 0; i < e.target.files.length; i++) {
                if (i > 0) {
                    text = text + " \n ";
                }
                text = text + e.target.files[i].name;
            }
            $(".small-" + position).text(text);
        }
        setInterval(function () { $scope.$apply(); }, 1);
    });
    $scope.clearFile = function (index) {
        $scope.listquestions[index].fileVal = "";
        setInterval(function () { $scope.$apply(); }, 1);
        $(".small-" + index).text('');
        $(".imgInp-" + index).val(null);
    };

    $scope.ShowFrag = function (questionId, index) {
        var foundquestion = $scope.listquestions.find(x => x.questionId === questionId);
        if (foundquestion.frags[index].data.choices[0].choiceId != null && foundquestion.frags[index].data.choices[0].choiceId != undefined && foundquestion.frags[index].data.choices[0].choiceId != "") {
            return false;
        }
        return true;
    };
    $scope.HasImageSelected = function (questionId, subImageId) {
        var foundquestion = $scope.listquestions.find(x => x.questionId === questionId);
        var exist = foundquestion.elements.find(x => x.option === subImageId);
        if (exist) {
            return true;
        }
        return false;
    };
    $scope.GetSubImageSource = function (questionId, subImageId) {
        var foundquestion = $scope.listquestions.find(x => x.questionId === questionId);
        var exist = foundquestion.elements.find(x => x.option === subImageId);
        if (exist) {
            return exist.src;
        }
        return null;
    };
    $scope.ShowSubImage = function (questionId, index) {
        var foundquestion = $scope.listquestions.find(x => x.questionId === questionId);
        if (foundquestion.elements != null) {
            var exist = foundquestion.elements.find(x => x.option === foundquestion.subImagens[index].subImageId)
            if (exist) {
                return false;
            }
        }
        return true;
    };
    $scope.InitRadioAlternatives = function (questionId, alternativeId) {
        var foundquestion = $scope.listquestions.find(x => x.questionId === questionId);
        var foundalternative = foundquestion.alternatives.find(x => x.alternativeId === alternativeId);
        if (foundalternative.innerchecked) {
            foundquestion.option = foundalternative.alternativeId
        }
    };
    $scope.InitRadioAlternativesCalc = function (questionId, alternativeId) {
        var foundquestion = $scope.listquestions.find(x => x.questionId === questionId);
        var foundalternative = foundquestion.alternativesCalculated.find(x => x.alternativeCalculatedId === alternativeId);
        if (foundalternative.innerchecked) {
            foundquestion.option = foundalternative.alternativeId
        }
    };
    $scope.HasSelected = function (questionId, groupChoiceId) {
        var foundquestion = $scope.listquestions.find(x => x.questionId === questionId);
        var foundGroup = foundquestion.groupChoices.find(x => x.groupChoiceId === groupChoiceId);
        for (var i = 0; i < foundGroup.choices.length; i++) {
            if (foundGroup.choices[i].selected) {
                return true;
            }
        }
        return false;
    };
    $scope.TriggerSelected = function (questionId, groupChoiceId, valIndex) {
        var foundquestion = $scope.listquestions.find(x => x.questionId === questionId);
        var foundGroup = foundquestion.groupChoices.find(x => x.groupChoiceId === groupChoiceId);

        return foundGroup.choices[valIndex].selected;
    };
    $scope.SaveProgress = function (questionId, evaluationId) {
    };
    $scope.SaveProgressToEnd = function (questionId, evaluationId) {
        var found = $scope.listquestions.find(x => x.questionId === questionId);

        switch (found.type) {
            case "SC": case "TF":
                $scope.AnswersEnExam.push({
                    "idquestion": found.questionId,
                    "type": found.type,
                    "num": "",
                    "option": found.option,
                    "elements": [],
                    "textessay": "",
                    "file": found.fileVal
                });
                break;
            case "MC":
                var foundarray = $scope.addedOptions.filter(x => x.questionId === questionId);
                var newarray = [];
                foundarray.forEach(element =>
                    newarray.push(element.answerId)
                );
                $scope.AnswersEnExam.push({
                    "idquestion": found.questionId,
                    "type": found.type,
                    "num": answer,
                    "option": "",
                    "elements": newarray,
                    "textessay": "",
                    "file": found.fileVal
                });
                break;
            case "PA":
                var array = [];
                for (var k = 0; k < found.subquestions.length; k++)
                    array.push("-");
                for (var k = 0; k < found.subquestions.length; k++) {
                    if (found.subquestions[k].selected == "") {
                        array[found.subquestions[k].index] = "-";
                    }
                    else {
                        array[found.subquestions[k].index] = found.subquestions[k].selected;
                    }
                }
                $scope.AnswersEnExam.push({
                    "idquestion": found.questionId,
                    "type": found.type,
                    "num": "",
                    "option": "",
                    "elements": array,
                    "textessay": "",
                    "file": found.fileVal
                });
                break;
            case "NU":
                var answer = "0";
                if (found.answer != undefined)
                    answer = found.answer.toString().replace(".", ",");
                $scope.AnswersEnExam.push({
                    "idquestion": found.questionId,
                    "type": found.type,
                    "num": answer,
                    "option": "",
                    "elements": [],
                    "textessay": "",
                    "file": found.fileVal
                });
                break;
            case "LW":
                var array = [];
                for (var k = 0; k < found.frags.length; k++) {
                    if (found.frags[k].choiceId != undefined) {
                        array.push(found.frags[k].choiceId);
                    }
                }
                $scope.AnswersEnExam.push({
                    "idquestion": found.questionId,
                    "type": found.type,
                    "num": "",
                    "option": "",
                    "elements": array,
                    "textessay": "",
                    "file": found.fileVal
                });
                break;
            case "DT":
                var array = [];
                found.elements;
                var foundfrags = found.frags.filter(x => x.type === "group");
                for (var k = 0; k < foundfrags.length; k++) {
                    if (foundfrags[k].data.choices[0] === undefined || foundfrags[k].data.choices[0].choiceId == "")
                        array.push("-");
                    else
                        array.push(foundfrags[k].data.choices[0].choiceId);
                }
                $scope.AnswersEnExam.push({
                    "idquestion": found.questionId,
                    "type": found.type,
                    "num": "",
                    "option": "",
                    "elements": array,
                    "textessay": ""
                });
                break;
            case "DI":
                var array = [];
                for (var k = 0; k < found.groupChoices.length; k++)
                    if (found.groupChoices[k] === undefined || found.groupChoices[k].datagroupchoices.subimagenid == "")
                        array.push("-");
                    else
                        array.push(found.groupChoices[k].datagroupchoices.subimagenid);
                $scope.AnswersEnExam.push({
                    "idquestion": found.questionId,
                    "type": found.type,
                    "num": "",
                    "option": "",
                    "elements": array,
                    "textessay": ""
                });
                break;
            case "IE":
                var array = [];
                for (var k = 0; k < found.groupChoices.length; k++)
                    if (found.groupChoices[k] === undefined || found.groupChoices[k].datagroupchoices.subinputid == "")
                        array.push("-");
                    else
                        array.push(found.groupChoices[k].datagroupchoices.subinputid);
                $scope.AnswersEnExam.push({
                    "idquestion": found.questionId,
                    "type": found.type,
                    "num": "",
                    "option": "",
                    "elements": array,
                    "textessay": ""
                });
                break;
            case "CA":

                var array = [];
                for (var k = 0; k < found.variables.length; k++)
                    array.push(found.variables[k].value);

                var answer = "";
                var option = "";
                if (found.alternativesCalculated.length === 1 && found.option != undefined)
                    answer = found.answer.toString().replace(".", ",");
                if (found.alternativesCalculated.length >= 2 && found.option != undefined)
                    option = found.option;
                $scope.AnswersEnExam.push({
                    "idquestion": found.questionId,
                    "type": found.type,
                    "num": answer,
                    "option": option,
                    "elements": array,
                    "textessay": "",
                    "file": found.fileVal
                });
                break;
            case "EN":
                var text = "";
                if (found.essay != undefined)
                    text = found.essay;
                $scope.AnswersEnExam.push({
                    "idquestion": found.questionId,
                    "type": found.type,
                    "num": "",
                    "option": "",
                    "elements": [],
                    "textessay": text,
                    "files": found.fileVal
                });
                break;
        }
    };
    $scope.NumberToLetter = function (num) {
        return String.fromCharCode(97 + num) + ". ";
    };

    $scope.prevQuestion = function () {
        if (!$scope.Evaluation.goBack) return;

        if ($scope.questionIndex > 0)
            $scope.questionIndex = $scope.questionIndex - 1;
    };
    $scope.nextQuestion = function () {
        if ($scope.questionIndex < $scope.listquestions.length - 1)
            $scope.questionIndex = $scope.questionIndex + 1;
    };
});
app.controller('ListAllTests', function (readParameters, $scope, $http) {

    $http.get("/web/Evaluations/ListAllEvaluations", {
        params: { "s": $scope.SectionId }
    }).then(function (result) {
        $scope.ListEvaluations = result.data;
    }).catch(function (result) {
        $scope.ListEvaluations = [];
    });

    $http.get("/web/Evaluations/ListAllEvaluationsProfessor", {
        params: { "s": $scope.SectionId }
    }).then(function (result) {
        $scope.ListEvaluationsProfessor = result.data;
    }).catch(function (result) {
        $scope.ListEvaluationsProfessor = [];
    });

    $scope.confirmEvaluation = function (evaluationId, Title, Body, ButtonOK, ButtonCancel, url) {

        swal({
            title: Title,
            text: Body,
            type: "info",
            showCancelButton: true,
            confirmButtonColor: "#0072B1",
            confirmButtonText: ButtonOK,
            cancelButtonText: ButtonCancel,
            closeOnConfirm: false,
            showLoaderOnConfirm: true
        }, function () {
            window.location.href = url;
        });
    };

    //$scope.showPopover = false;
    $scope.onChange = false;
    $scope.changeStatus = function (exam) {
        if ($scope.onChange)
            return;
        $scope.onChange = true;
        $http.get("/web/evaluations/change-status", {
            params: { "e": exam.evaluationId }
        }).then(function (result) {
            $scope.onChange = false;
            exam.show = result.data;
        }).catch(function (result) {
            $scope.onChange = false;
        });
    };

    $scope.DeleteExam = function (index, Title, Message, Button, ButtonCancel) {
        swal({
            title: Title,
            text: Message,
            type: "warning",
            showCancelButton: true,
            confirmButtonColor: "#DD6B55",
            confirmButtonText: Button,
            cancelButtonText: ButtonCancel,
            closeOnConfirm: false,
            showLoaderOnConfirm: true
        },
            function (isconfirm) {
                if (isconfirm) {
                    $http.post("/web/Evaluations/DeleteEvaluation", {
                        "s": $scope.SectionId,
                        "e": $scope.ListEvaluationsProfessor[index].evaluationId
                    }).then(function (result) {
                        if (result.data.type === "Error") {
                            swal({
                                title: result.data.title,
                                text: result.data.body,
                                type: "error",
                                showCancelButton: false,
                                confirmButtonColor: "#EF5350",
                                confirmButtonText: "Ok",
                                closeOnConfirm: false
                            }, function () {
                                window.location.reload();
                            });
                        } else if (result.data.type === "Success") {
                            swal({
                                title: result.data.title,
                                text: result.data.body,
                                type: "success",
                                showCancelButton: false,
                                confirmButtonColor: "#66BB6A",
                                confirmButtonText: "Ok",
                                cancelButtonText: result.data.cancel,
                                closeOnConfirm: false
                            }, function () {
                                window.location.href = result.data.url;
                            });
                        }
                    }).catch(function (result) {
                        swal({
                            title: result.data.title,
                            text: result.data.message,
                            type: "error",
                            showCancelButton: false,
                            confirmButtonColor: "#EF5350",
                            confirmButtonText: "Ok",
                            closeOnConfirm: false
                        }, function () {
                            window.location.href = window.location.href;
                        });
                    });
                }
            })
    }
});
app.controller('AddTest', function (readParameters, $scope, $http) {
    //exam
    $scope.evaluation = {};
    $scope.evaluation.Attempts = -1;
    $scope.evaluation.IsShuffle = true;
    $scope.evaluation.IsPublished = true;
    $scope.evaluation.CanEditDates = false;
    $scope.evaluation.CanEdit = true;
    $scope.min = 10;
    $scope.EvaluationId = readParameters.get("e");
    $http.get("/web/Evaluations/GetExamDetail", {
        params: { "e": $scope.EvaluationId }
    }).then(function (result) {
        var loader = document.getElementById("loader2");
        loader.style.display = "none";
        if (result.data.error === "Error") {
            $scope.evaluation.DateBegin = result.data.dateBegin;
            $scope.evaluation.DateEnd = result.data.dateEnd;
            $scope.evaluation.Minutes = 60;
            $scope.evaluation.QuestionPaging = false;
            $scope.evaluation.TimePerQuestion = false;
            $scope.evaluation.IsRecovery = false;
            $scope.evaluation.GoBack = false;
            $scope.evaluation.questions = 0;
            $scope.evaluation.QuestionLimit = null;
            $scope.evaluation.IsLimited = false;
            $scope.evaluation.Show = true;
            $scope.segments = [];
            $scope.questions = [];
            $scope.recoveryStudents = [];
        }
        else {
            $scope.evaluation = {};
            $scope.loadSegments();

            $http.get("/web/Evaluations/ListQuestions", {
                params: { "e": $scope.EvaluationId }
            }).then(function (result) {
                $scope.questions = result.data;
                if (result.data == null) {
                    $scope.ListQuestions = [];
                }
            }).catch(function (result) {
                $scope.ListQuestions = [];
            });

            $scope.evaluation.questions = result.data.questions;
            $scope.evaluation.DateBegin = result.data.dateBeginO;
            $scope.evaluation.DateEnd = result.data.dateEndO;
            $scope.evaluation.Title = result.data.title;
            $scope.evaluation.Description = result.data.description;
            $scope.evaluation.QuestionLimit = result.data.questionLimit;
            $scope.evaluation.IsLimited = $scope.evaluation.QuestionLimit != null;

            $("#Description").summernote('code', result.data.description);

            $scope.evaluation.Minutes = result.data.minutes;
            $scope.evaluation.contentId = result.data.contentId;
            $scope.evaluation.EvaluationId = result.data.examId;
            $scope.evaluation.QuestionPaging = result.data.questionPaging;
            $scope.evaluation.TimePerQuestion = result.data.timePerQuestion;
            $scope.evaluation.IsRecovery = result.data.isRecovery;
            $scope.evaluation.GoBack = result.data.goBack;
            $scope.evaluation.IsShuffle = result.data.isShuffle;
            $scope.evaluation.IsPublished = result.data.isPublished;
            $scope.evaluation.CanEditDates = result.data.canEditDates;
            $scope.evaluation.CanEdit = result.data.canEdit;
            $scope.evaluation.Attempts = result.data.attempts;
            $scope.evaluation.Show = result.data.show;
            $scope.evaluation.RecoveryStudents = result.data.recoveryStudents;
            $scope.evaluation.FeedBacksExam = [];
            if (result.data.feedBacksExam != null) {
                for (var i = 0; i < result.data.feedBacksExam.length; i++) {
                    $scope.evaluation.FeedBacksExam.push({
                        "FeedBackExamId": result.data.feedBacksExam[i].feedBackExamId,
                        "Start": result.data.feedBacksExam[i].start,
                        "End": result.data.feedBacksExam[i].end,
                        "Text": result.data.feedBacksExam[i].text
                    });
                }
            }
        }
        if ($scope.evaluation.CanEditBeginDate) {
            $('#DateBegin').data("DateTimePicker").minDate($scope.evaluation.DateBegin);
        } else {
            $('#DateBegin').data("DateTimePicker").minDate(moment());
        }

        $('#DateEnd').data("DateTimePicker").minDate(moment());

        $("#DateBegin").on("dp.change", function (e) {
            $('#DateEnd').data("DateTimePicker").minDate($('#DateBegin').data("DateTimePicker").date());
            $('#DateEnd').data("DateTimePicker").date(new Date($('#DateBegin').data("DateTimePicker").date() + 86400000).toLocaleString());

        });

        $("#selectoriIntent").find("option").eq(0).remove();
    }).catch(function (result) {
        $("#selectoriIntent").find("option").eq(0).remove();
    });

    $http.get("/web/Evaluations/GetTest", {
        params: { "s": $scope.SectionId }
    }).then(function (result) {
        $scope.ListTest = result.data;
    });

    $http.get("/web/unit/listbysection", {
        params: { "s": $scope.SectionId }
    }).then(function (result) {
        $scope.listContents = result.data;
    }).catch(function (result) {
        $scope.listContents = [];
    });
    $scope.UpdateModel = function () {
        $scope.evaluation.DateBegin = $("#DateBegin").val();
        $scope.evaluation.DateEnd = $("#DateEnd").val();
    }
    //feedback
    $scope.evaluation.FeedBacksExam = [];
    $scope.error = false;
    $scope.errorText = false;
    $scope.validateRange = function () {
        if ($scope.evaluation.FeedBacksExam.length === 0) {
            $scope.error = false;
            return;
        }
        $scope.error = true;
        if ($scope.evaluation.FeedBacksExam[$scope.evaluation.FeedBacksExam.length - 1].End != 20)
            return;
        if ($scope.evaluation.FeedBacksExam[0].Start != 0)
            return;
        for (var i = 0; i < $scope.evaluation.FeedBacksExam.length; i++) {
            $scope.evaluation.FeedBacksExam[i].Start = parseFloat($scope.evaluation.FeedBacksExam[i].Start);
            $scope.evaluation.FeedBacksExam[i].End = parseFloat($scope.evaluation.FeedBacksExam[i].End);
        }

        if ($scope.evaluation.FeedBacksExam.length > 1)
            for (var i = 0; i < $scope.evaluation.FeedBacksExam.length - 1; i++) {
                var firstEnd = parseFloat($scope.evaluation.FeedBacksExam[i].End);
                var nextStart = parseFloat($scope.evaluation.FeedBacksExam[i + 1].Start);
                if (firstEnd + 0.1 != nextStart)
                    return;
            }
        $scope.error = false;
    };
    $scope.validateText = function () {
        $scope.errorText = false;
        for (var i = 0; i < $scope.evaluation.FeedBacksExam.length; i++)
            if ($scope.evaluation.FeedBacksExam[i].Text === "")
                $scope.errorText = true;
    }
    $scope.addFeedBackExam = function () {
        $scope.evaluation.FeedBacksExam.push({
            "FeedBackExamId": "",
            "Start": 0.00,
            "End": 20.00,
            "Text": ""
        });
    }
    $scope.deleteFeedBackExam = function (index) {
        $scope.evaluation.FeedBacksExam.splice(index, 1);
        if ($scope.evaluation.FeedBacksExam.length === 0) {
            $scope.errorText = $scope.error = false;
        }
    }
    $scope.SendPost = function (evaluation) {
        $http({
            method: 'POST',
            url: '/web/evaluations/AddEvaluation',
            data: _app.functions.toFormData(evaluation),
            headers: { 'Content-Type': undefined }
        }).then(function (result) {
            if (result.data.type === "Error") {
                swal({
                    title: result.data.title,
                    text: result.data.message,
                    type: "error",
                    showCancelButton: false,
                    confirmButtonColor: "#EF5350",
                    confirmButtonText: "Ok",
                    closeOnConfirm: false
                }, function () {
                    location.reload();
                });
            } else if (result.data.type === "Success") {
                swal({
                    title: result.data.title,
                    text: result.data.message,
                    type: "success",
                    showCancelButton: false,
                    confirmButtonColor: "#66BB6A",
                    confirmButtonText: "Ok",
                    cancelButtonText: result.data.cancel,
                    closeOnConfirm: false
                }, function () {
                    window.location.href = result.data.url;
                });
            }
        }).catch(function (result) {
            _app.functions.alert('error', result.data.title, result.data.text, result.data.url);
        }).finally(function () {
            $scope.loader(false);
        });
    };
    //save
    $scope.SaveExam = function () {
        if ($scope.SectionId != null) {
            var loader = document.getElementById("loader2");
            loader.style.height = (loader.parentNode.getBoundingClientRect().height + 13) + "px";
            loader.style.width = (loader.parentNode.getBoundingClientRect().width + 8) + "px";
            loader.style.marginTop = "-" + (loader.parentNode.getBoundingClientRect().height - 6) + "px";
            loader.style.marginLeft = "-17px";
            loader.style.display = "block";
        }
        else {
            var loader = document.getElementById("loader");
            loader.style.height = loader.parentNode.getBoundingClientRect().height + "px";
            loader.style.width = loader.parentNode.getBoundingClientRect().width + "px";
            loader.style.marginTop = "-" + loader.parentNode.getBoundingClientRect().height + "px";
            loader.style.display = "block";
        }

        var feedbacks = [];

        for (var i = 0; i < $scope.evaluation.FeedBacksExam.length; i++) {
            feedbacks.push({
                feedBackExamId: $scope.evaluation.FeedBacksExam[i].FeedBackExamId,
                start: $scope.evaluation.FeedBacksExam[i].Start.toString().replace(".", ","),
                end: $scope.evaluation.FeedBacksExam[i].End.toString().replace(".", ","),
                text: $scope.evaluation.FeedBacksExam[i].Text
            });
        }

        var evaluation = {
            ExamId: $scope.EvaluationId,
            SectionId: $scope.SectionId,
            Title: $scope.evaluation.Title,
            Description: $("#Description").val(),
            contentId: $scope.evaluation.contentId,
            DateBegin: $scope.evaluation.DateBegin,
            DateEnd: $scope.evaluation.DateEnd,
            Minutes: $scope.evaluation.Minutes,
            Show: $scope.evaluation.Show,
            IsShuffle: $scope.evaluation.IsShuffle,
            QuestionPaging: $scope.evaluation.QuestionPaging,
            TimePerQuestion: $scope.evaluation.TimePerQuestion,
            IsRecovery: $scope.evaluation.IsRecovery,
            GoBack: $scope.evaluation.GoBack,
            IsPublished: $scope.evaluation.IsPublished,
            CanEditDates: $("#CanEditDates").val(),
            RecoveryStudents: $scope.evaluation.RecoveryStudents,
            QuestionLimit: $scope.evaluation.QuestionLimit,
            Attempts: $scope.evaluation.Attempts,
            FeedBacksExam: feedbacks,
        };
        if ($scope.evaluation.CanEditDates) {
            swal({
                title: "¿Está seguro?",
                text: "Algunos datos no podrán ser editados.",
                type: "warning",
                showCancelButton: true,
                confirmButtonColor: "#DD6B55",
                confirmButtonText: "Guardar",
                cancelButtonText: "Cancelar",
                closeOnConfirm: false,
                showLoaderOnConfirm: true
            },
                function (isconfirm) {
                    if (isconfirm) {
                        $scope.SendPost(evaluation);
                    }
                    var loader2 = document.getElementById("loader2");
                    var loader = document.getElementById("loader");
                    loader.style.display = "none";
                    loader2.style.display = "none";
                })
        } else {
            $scope.SendPost(evaluation);
        }
    }
    $scope.NumberToLetter = function (num) {
        return String.fromCharCode(97 + num) + ". ";
    };
    $scope.htmlToPlainText = function (html) {
        jQuery('<div>').html(html).text();
    };

    $scope.changeLimit = function () {
        if ($scope.evaluation.IsLimited) {
            $scope.evaluation.QuestionLimit = 10;
        }
        else {
            $scope.evaluation.QuestionLimit = null;
        }
    };

    $scope.validateQuestionLimit = function () {
        if ($scope.evaluation.QuestionLimit == undefined)
            $scope.evaluation.QuestionLimit = 10;
    };

    $scope.confirm = function () {
        if ($scope.evaluation.TimePerQuestion == true) {
            swal({
                title: "Advertencia",
                text: "Se deshabilitará cantidad de preguntas y secciones",
                type: "warning",
                showCancelButton: true,
                confirmButtonColor: "#DD6B55",
                confirmButtonText: "Ok",
                cancelButtonText: "Cancelar",
                closeOnConfirm: true,
                showLoaderOnConfirm: false,
                allowOutsideClick: false,
            }, function (isconfirm) {
                if (isconfirm) {
                    $scope.evaluation.QuestionPaging = true;
                    $scope.evaluation.GoBack = false;
                    $scope.evaluation.IsLimited = false;
                    $scope.evaluation.QuestionLimit = null;
                }
                else {
                    $scope.evaluation.TimePerQuestion = false;
                    $scope.evaluation.QuestionPaging = false;
                }
                setInterval(function () { $scope.$apply(); }, 1);
            });
        }
    };


    $scope.loader = function (status) {
        if (!status) {
            $("#loader").hide();
            return;
        }

        var loader = document.getElementById("loader");
        loader.style.height = loader.parentNode.getBoundingClientRect().height + "px";
        loader.style.width = loader.parentNode.getBoundingClientRect().width + "px";
        loader.style.marginTop = "-" + loader.parentNode.getBoundingClientRect().height + "px";
        loader.style.display = "block";
    };

    //segments

    $scope.segment = { id: '', name: '', examId: $scope.EvaluationId, questions: 0 };
    $scope.selectedQuestions = [];

    $scope.selectSegment = function (segment) {
        $scope.segment = segment;
        $("#question-segment").modal("show");
    };
    $scope.addSegment = function () {
        $scope.clearSegment();
        $("#add-segment").modal("show");
    };
    $scope.clearSegment = function () {
        $scope.segment = {
            id: '',
            name: '',
            examId: $scope.EvaluationId,
            questions: 0
        };
    };
    $scope.loadSegments = function () {
        $http.get("/web/Evaluations/ListSegments", {
            params: { "e": $scope.EvaluationId }
        }).then(function (result) {
            $scope.segments = result.data;
        }).catch(function (result) {
            $scope.segments = [];
        });
    };
    $scope.saveSegment = function () {
        $("#add-segment").modal("hide");

        $http({
            method: 'POST',
            url: '/web/evaluations/AddSegment',
            data: _app.functions.toFormData($scope.segment),
            headers: { 'Content-Type': undefined }
        }).then(function (result) {
            if ($scope.segment.id == '') {
                result.data.questions = 0;
                $scope.segments.push(result.data);
            }
            else {
                $scope.segments[$scope.segmentIndex].name = result.data.name;
            }
        }).catch(function (result) {
            swal({
                title: result.data.title,
                text: result.data.body,
                type: "error",
                showCancelButton: false,
                confirmButtonColor: "#EF5350",
                confirmButtonText: result.data.cancel,
                closeOnConfirm: true
            });
        }).finally(function () {
            $scope.clearSegment();
        });
    };
    $scope.editSegment = function (segment, index) {
        $scope.segmentIndex = index;
        $scope.segment = {
            id: segment.id,
            name: segment.name,
            examId: segment.examId
        };
        $("#add-segment").modal("show");
    };

    var filterBySegmentId = function (obj) {
        if (obj.examSegmentId == $scope.segment.id) return true;
        else return false;
    }

    $scope.deleteSegment = function (id, index) {
        var filter = $scope.questions.filter(filterBySegmentId);
        $http.post(`/web/Evaluations/DeleteSegment/${id}`).then(function (result) {
            $scope.segments.splice(index, 1);
            if (filter.length > 0) {
                for (var i = 0; i < filter.length; i++) {
                    filter[i].examSegmentId = null;
                }
            }
        }).catch(function (result) {
            swal({
                title: result.data.title,
                text: result.data.body,
                type: "error",
                showCancelButton: false,
                confirmButtonColor: "#EF5350",
                confirmButtonText: result.data.cancel,
                closeOnConfirm: true
            });
        });
    };

    $scope.selectQuestion = function (question) {
        if ($scope.segment.id == '') return;
        var filter = $scope.questions.filter(filterBySegmentId);
        if (filter.length > 0) {
            if (question.value != filter[0].value) {
                _app.functions.alert('info', '', 'Las preguntas deben tener el mismo puntaje dentro de una sección');
                return;
            }
        }

        let index = $scope.selectedQuestions.indexOf(question.questionId);
        if (index > -1) {
            $scope.selectedQuestions.splice(index, 1);
            if (question.examSegmentId == null) {
                question.examSegmentId = $scope.segment.id;
            }
            else {
                question.examSegmentId = null;
            }
        }
        else {
            $scope.selectedQuestions.push(question.questionId);
            if (question.examSegmentId == null) {
                question.examSegmentId = $scope.segment.id;
            }
            else {
                question.examSegmentId = null;
            }
        }
    };

    $scope.questionsWithoutSegment = function () {
        if ($scope.questions == undefined)
            return 0;
        if ($scope.questions.length == 0)
            return 0;
        return $scope.questions.filter(e => e.examSegmentId == null).length;
    };

    $scope.undoChanges = function () {
        $http.get("/web/Evaluations/ListQuestions", {
            params: { "e": $scope.ExamId }
        }).then(function (result) {
            $scope.ListQuestions = result.data;
            $scope.selectedQuestions = [];
        }).catch(function (result) {
        });
    };

    $scope.linkQuestions = function () {
        var data = {
            list: $scope.selectedQuestions,
            segmentId: $scope.segment.id
        };

        $http({
            method: 'POST',
            url: '/web/evaluations/LinkQuestions',
            data: _app.functions.toFormData(data),
            headers: { 'Content-Type': undefined }
        }).then(function (result) {
            $scope.loadSegments();
        }).catch(function (result) {
            swal({
                title: result.data.title,
                text: result.data.body,
                type: "error",
                showCancelButton: false,
                confirmButtonColor: "#EF5350",
                confirmButtonText: result.data.cancel,
                closeOnConfirm: true
            });
        }).finally(function () {

            $scope.selectedQuestions = [];

            $http.get("/web/Evaluations/ListQuestions", {
                params: { "e": $scope.ExamId }
            }).then(function (result) {
                $scope.ListQuestions = result.data;
            }).catch(function (result) {
                $scope.ListQuestions = [];
            });
        });
    };

    //students

    $scope.loadStudents = function () {
        $http.get(`/alumnos/${$scope.SectionId}`, {
        }).then(function (result) {
            $scope.students = result.data;
        }).catch(function (result) {
            $scope.students = [];
        });
    };

    $scope.loadStudents();

    $scope.loadModalStudents = function () {
        $("#add-student").modal("show");
    };

    $scope.studentClass = function (student) {
        if ($scope.evaluation.RecoveryStudents == undefined)
            return "fa-plus";

        let index = $scope.evaluation.RecoveryStudents.indexOf(student.id);
        if (index > -1) {
            return "fa-minus";
        }
        else {
            return "fa-plus";
        }
    };

    $scope.selectStudents = function (student) {
        if ($scope.evaluation.RecoveryStudents == undefined)
            $scope.evaluation.RecoveryStudents = [];

        let index = $scope.evaluation.RecoveryStudents.indexOf(student.id);
        if (index > -1) {
            $scope.evaluation.RecoveryStudents.splice(index, 1);
        }
        else {
            $scope.evaluation.RecoveryStudents.push(student.id);
        }
    };
});
app.controller('AddQuestion', function (readParameters, $scope, $http, $timeout, $controller, fileReader, $sce) {

    function shuffle(a) {
        var j, x, i;
        for (i = a.length - 1; i > 0; i--) {
            j = Math.floor(Math.random() * (i + 1));
            x = a[i];
            a[i] = a[j];
            a[j] = x;
        }
        return a;
    };

    $scope.html = function (html) {
        return $sce.trustAsHtml(html);
    };

    //init
    $scope.totalPoints = 0;
    $scope.ExamId = readParameters.get("e");
    $scope.InitialData = function () {
        $scope.question = {};
        $scope.question.QuestionId = "";
        $scope.question.description = "";
        $scope.question.fileVal = null;
        $scope.question.isImage = false;
        $scope.question.imageheight = "";
        $scope.question.value = "5.00";
        $scope.question.type = "";
        $scope.question.ExamId = $scope.ExamId;
        $scope.question.imageRoute = "";
        $scope.question.w = 0.00;
        $scope.question.h = 0.00;
        $scope.question.a = 0.00;
        $scope.question.feedbackHigh = "";
        $scope.question.feedbackMedium = "";
        $scope.question.feedbackLow = "";
        $scope.question.alternatives = [];
        $scope.question.subQuestions = [];
        $scope.question.numbers = [];
        $scope.question.GroupChoices = [];
        $scope.question.subImagens = [];
        $scope.question.subInputs = [];
        $scope.question.format = "";
        $scope.question.count = 2;
        $scope.question.alternativesCalc = [];
        $scope.question.variables = [];
        $scope.question.fileNeeded = false;
        $scope.question.rubricType = 0;

        if ($scope.type == "EN") {
            $scope.question.rubrics = [{
                id: "",
                score: parseFloat($scope.question.value),
                description: "General",
                details: [{
                    id: '',
                    score: 0,
                    description: 'Nivel 1',
                    deleted: false
                }, {
                    id: '',
                    score: 0,
                    description: 'Nivel 2',
                    deleted: false
                }],
                deleted: false
            }]
        }

        $scope.validRubric = true;
    };
    $scope.question = {};
    $scope.question.type = "";
    $scope.Clear = function () {
        if ($scope.question.type === '') {
            window.location.href = "/web/Evaluations/AddEvaluation?s=" + $scope.SectionId + "&e=" + $scope.ExamId;
            $scope.apply;
        }
        else {
            $scope.apply;
            $scope.optionSelected = -1;
            $scope.optionsChecked = [];
            $scope.question = {};
            $scope.question.type = '';
        }
    };
    $scope.fileNeededCheck = function () {
        if ($scope.question.fileNeeded) {
            $scope.question.fileNeeded = false;
        } else {
            $scope.question.fileNeeded = true;
        }
    }

    $scope.Analize = function () {
        if ($scope.question.type == "LW") {
            //$scope.question.description = $($("#Description").summernote('code')).text().replaceAll("&nbsp;", "");
            $scope.question.description = $("#Description").summernote('code').replaceAll("&nbsp;", "").replace(/<[^>]+>/g, '');;
            $scope.AnalizeLW();
        }
        else if ($scope.question.type == "DT") {
            //$scope.question.description = $($("#Description").summernote('code')).text().replaceAll("&nbsp;", "");
            $scope.question.description = $("#Description").summernote('code').replaceAll("&nbsp;", "").replace(/<[^>]+>/g, '');;
            $scope.AnalizeDT();
        }
        else if ($scope.question.type == "CA") {
            $scope.AnalizeCA();
        }
    };

    //MC
    $scope.optionsChecked = [];
    $scope.optionChecked = function (index) {
        //verificar que no exista en el array
        var found = jQuery.inArray(index, $scope.optionsChecked);
        if (found >= 0) {
            // Element was found, remove it.
            $scope.question.alternatives[index].isValid = false;
            $scope.optionsChecked.splice(found, 1);
        } else {
            // Element was not found, add it.
            $scope.optionsChecked.push(index);
            $scope.question.alternatives[index].isValid = true;
        }
        $scope.AllValid();
    };
    $scope.DeleteCheckAnswers = function (index) {
        $scope.question.alternatives.splice(index, 1);
        var i = $scope.optionsChecked.indexOf(index);
        if (i > -1) {
            $scope.optionsChecked.splice(i, 1);
        }
    };
    $scope.AddCheckAnswers = function () {
        $scope.question.alternatives.push({ "alternativeId": "", "isValid": false, "description": "", "percentage": '0' });
    };
    $scope.VerifyMC = function () {
        var validanswer = 0;
        var invalidanswer = 0;
        var validPercentage = 0.0;
        var invalidPercentage = 0.0;
        for (var i = 0; i < $scope.preview.checkeds.length; i++) {
            //verificar que sea una de las respuestas correctas 
            if ($scope.question.alternatives[$scope.preview.checkeds[i]].isValid) {
                var altpercentage = $scope.question.alternatives[$scope.preview.checkeds[i]].percentage;
                validPercentage = validPercentage + parseFloat(altpercentage);
                validanswer++;
            } else {
                var altpercentage = $scope.question.alternatives[$scope.preview.checkeds[i]].percentage;
                invalidPercentage = invalidPercentage + parseFloat(altpercentage);
                invalidanswer++;
            }
        }

        if (validanswer == $scope.optionsChecked.length && invalidanswer == 0) {
            $scope.preview.feedback = $scope.question.feedbackHigh;
        } else if (validanswer > 0 && validanswer <= $scope.optionsChecked.length && validanswer >= invalidanswer) {
            $scope.preview.feedback = $scope.question.feedbackMedium;
        } else {
            $scope.preview.feedback = $scope.question.feedbackLow;
        }

        var totalscore = (validPercentage + invalidPercentage) * $scope.question.value;
        $scope.preview.score = ((totalscore < 0 ? 0 : totalscore) / 100).toFixed(2);
        if ($scope.preview.score > $scope.question.value) {
            $scope.preview.score = $scope.question.value;
        }
    }

    $scope.AllValid = function () {
        var total = 100.00;
        for (var t = 0; t < $scope.question.alternatives.length; t++) {
            if ($scope.question.alternatives[t].isValid && $scope.question.alternatives[t].percentage != undefined && $scope.question.alternatives[t].percentage != "") {
                total = total - parseFloat($scope.question.alternatives[t].percentage)
            }
        }
        if (total.toFixed(2) == 0) {
            return true;
        }
        return false;
    }
    //SC 
    $scope.optionSelected = -1;
    $scope.selectOption = function (index) {
        $scope.optionSelected = index;
    };
    $scope.AddInputsAnswers = function () {
        $scope.question.alternatives.push({ "alternativeId": "", "isValid": false, "description": "", percentage: 0 });
    };
    $scope.DeleteInputsAnswers = function (index) {
        $scope.question.alternatives.splice(index, 1);
        if ($scope.optionSelected === index)
            $scope.optionSelected = -1;
    };

    $scope.selectFile = function (index, file) {
        var reader = new FileReader();
        reader.readAsDataURL(file);
        reader.onload = function () {
            $scope.question.alternatives[index].file = file;
            $scope.question.alternatives[index].imageUrl = reader.result;
        };
        setInterval(function () { $scope.$apply(); }, 2);
    };

    $scope.clearFileAlternative = function (index) {
        $scope.question.alternatives[index].file = undefined;
        $scope.question.alternatives[index].imageUrl = undefined;
    }

    //NU 
    $scope.ErrorNumbers = false;
    $scope.AddNumber = function () {
        $scope.question.numbers.push({ "NumberId": "", "answer": "0.00", "error": "0.00" });
    };
    $scope.DeleteNumber = function (index) {
        $scope.question.numbers.splice(index, 1);
    };
    $scope.RefreshNumber = function () {
        var numbers = $(".number");
        for (var i = 0; i < numbers.length; i++) {
            if (isNaN(numbers[i].value)) {
                $scope.question.numbers[i].answer = "0.00";
            }
            else
                $scope.question.numbers[i].answer = Number(numbers[i].value).toFixed(2);
        }
        $scope.apply;
    };
    $scope.DuplicateNumber = function () {
        for (var i = 0; i < $scope.question.numbers.length; i++)
            for (var j = i + 1; j < $scope.question.numbers.length; j++) {
                if ($scope.question.numbers[i].answer === $scope.question.numbers[j].answer) {
                    $scope.ErrorNumbers = true;
                    return;
                }
            }
        $scope.ErrorNumbers = false;
        $scope.apply;
    };
    $scope.RefreshError = function () {
        var errors = $(".error");
        for (var i = 0; i < errors.length; i++) {
            if (isNaN(errors[i].value)) {
                errors[i].value = "0.00";
            }
            else
                errors[i].value = Number(errors[i].value).toFixed(2);
        }
        $scope.apply;
    }
    $scope.VerifyNU = function () {
        for (var i = 0; i < $scope.question.numbers.length; i++) {
            if ($scope.preview.answer >= (Number($scope.question.numbers[i].answer) - Number($scope.question.numbers[i].error)) && $scope.preview.answer <= (Number($scope.question.numbers[i].answer) + Number($scope.question.numbers[i].error))) {
                $scope.preview.feedback = $scope.question.feedbackHigh;
                $scope.preview.score = $scope.question.value;
                return;
            }
            else {
                $scope.preview.feedback = $scope.question.feedbackLow;
                $scope.preview.score = "0.00";
            }
        }
    }

    //PA
    $scope.AddSubQuestion = function () {
        $scope.question.subQuestions.push({ "SubQuestionId": "", "description": "", "answer": "", "isDistractor": "" });
    };
    $scope.DeleteSubQuestion = function (index) {
        $scope.question.subQuestions.splice(index, 1);
    };
    $scope.VerifyPA = function () {
        var cont = 0;//correctas
        var distractorCont = 0;
        for (var i = 0; i < $scope.preview.subquestions.length; i++) {
            if ($scope.preview.subquestions[i].selected != undefined && $scope.preview.subquestions[i].selected != '' && !$scope.preview.subquestions[i].isDistractor) {
                if (parseInt($scope.preview.subquestions[i].selected) === (parseInt($scope.preview.subquestions[i].index) + 1)) {
                    cont++;
                }
            } else {
                distractorCont++;
            }
        }
        $scope.preview.score = (cont / ($scope.question.subQuestions.length - distractorCont) * $scope.question.value).toFixed(2);
        $scope.preview.feedback = ($scope.preview.score === '0.00') ? $scope.question.feedbackLow : ($scope.preview.score === $scope.question.value) ? $scope.question.feedbackHigh : $scope.question.feedbackMedium;
    };
    $scope.addedDistractor = [];
    $scope.HasDistractor = function (index) {
        return $scope.question.subQuestions[index].isDistractor;
    };
    $scope.DistractorChecked = function (index) {
        var found = $scope.addedDistractor.filter(obj => obj == $scope.question.subQuestions[index].subQuestionId);
        $scope.question.subQuestions[index].answer = "";
        if (found >= 0) {
            $scope.addedDistractor.push($scope.question.subQuestions[index].subQuestionId);
            $scope.question.subQuestions[index].isDistractor = true;
        } else {
            $scope.addedDistractor.splice(found, 1);
            $scope.question.subQuestions[index].isDistractor = false;
        }
    };
    $scope.CheckDistractor = function (index, checkk) {
        var found = $scope.addedDistractor.filter(obj => obj == $scope.question.subQuestions[index].subQuestionId);
        if ($scope.question.subQuestions[index].isDistractor && found.length == 0) {
            $scope.addedDistractor.push($scope.question.subQuestions[index].subQuestionId);
        }
    };
    //LW
    $scope.groups = [];
    $scope.selections = [];
    $scope.GenerateFields = function () {
        var text = $scope.question.description;
        $scope.frags = [];
        var indexGroups = 0;
        var index = 0;
        for (var i = 0; i < text.length - 3; i++) {
            switch (text[i]) {
                case '[':
                    if (text[i + 1] === '[' && text[i + 2] === ']' && text[i + 3] === ']') {
                        if (index != i)
                            $scope.frags.push({ "type": "text", "data": $scope.question.description.substring(index, i) });
                        i = i + 3;
                        index = i + 1;
                        $scope.frags.push({ "type": "group", "data": $scope.question.GroupChoices[indexGroups] });
                        indexGroups++;
                    } break;
                case ' ':
                    $scope.frags.push({ "type": "text", "data": $scope.question.description.substring(index, i) });
                    index = i + 1;
                    break;
            }
        }
        if (index != $scope.question.description.length)
            $scope.frags.push({ "type": "text", "data": $scope.question.description.substring(index, $scope.question.description.length) });
    };
    $scope.AnalizeLW = function () {
        var length = $scope.groups.length;
        var text = $scope.question.description;
        $scope.groups = [];
        for (var i = 0; i < text.length - 3; i++) {
            switch (text[i]) {
                case '[':
                    if (text[i + 1] === '[' && text[i + 2] === ']' && text[i + 3] === ']') {
                        $scope.groups.push(i);
                        i = i + 3;
                    } break;
            }
        }
        if (length < $scope.groups.length)
            for (var i = 0; i < $scope.groups.length - length; i++) {
                $scope.question.GroupChoices.push({
                    "groupChoiceId": "",
                    "choices": [
                        { "choiceId": "", "description": "", "selected": false },
                        { "choiceId": "", "description": "", "selected": false }
                    ]
                });
                $scope.selections.push({ "choiceId": "", "description": "", "selected": false });
            }
        else
            for (var i = 0; i < length - $scope.groups.length; i++) {
                $scope.question.GroupChoices.splice(-1, 1);
                $scope.selections.splice({ "choiceId": "", "description": "", "selected": false }, 1);
            }
    };
    $scope.AddChoice = function (index) {
        $scope.question.GroupChoices[index].choices.push({ "choiceId": "", "description": "", "selected": false });
    };
    $scope.DeleteChoice = function (i, j) {
        var found = $scope.selections.filter(obj => obj.choiceId == $scope.question.GroupChoices[i].choices[j].choiceId && obj.groupChoiceId == $scope.question.GroupChoices[i].choices[j].groupChoiceId);
        if (found.length > 0) {
            $scope.selections.splice($scope.selections.indexOf(found), 1);
        }
        $scope.question.GroupChoices[i].choices.splice(j, 1);
    };
    $scope.allGroupValid = function (i, j) {
        for (var k = 0; k < $scope.question.GroupChoices[i].choices.length; k++) {
            if ($scope.question.GroupChoices[i].choices[k].selected) {
                return true;
            }
        }
        return false;
    };
    $scope.selectChoice = function (i, j) {
        for (var k = 0; k < $scope.question.GroupChoices[i].choices.length; k++)
            $scope.question.GroupChoices[i].choices[k].selected = false;
        $scope.question.GroupChoices[i].choices[j].selected = true;
        $scope.selections.push($scope.question.GroupChoices[i].choices[j]);
    };
    $scope.initChoices = function (i, j, selected) {
        var found = $scope.selections.filter(obj => obj.choiceId == $scope.question.GroupChoices[i].choices[j].choiceId && obj.groupChoiceId == $scope.question.GroupChoices[i].choices[j].groupChoiceId);

        if (found.length == 0 && selected) {
            $scope.selections.push($scope.question.GroupChoices[i].choices[j]);
        }
        return selected;
    };
    $scope.VerifyLW = function () {
        var selectionsPreview = [];
        for (var i = 0; i < $scope.question.GroupChoices.length; i++)
            selectionsPreview.push($scope.question.GroupChoices[i].Choice);
        var cont = 0;
        for (var i = 0; i < $scope.question.GroupChoices.length; i++) {
            if ($scope.selections[i] === selectionsPreview[i])
                cont++;
        }
        $scope.preview.score = (cont / $scope.question.GroupChoices.length * $scope.question.value).toFixed(2);
        $scope.preview.feedback = ($scope.preview.score === "0.00") ? $scope.question.feedbackLow : ($scope.preview.score === $scope.question.value) ? $scope.question.feedbackHigh : $scope.question.feedbackMedium;
    };

    //DT
    $scope.AnalizeDT = function () {
        var length = $scope.groups.length;
        var text = $scope.question.description;
        $scope.groups = [];
        for (var i = 0; i < text.length - 3; i++) {
            switch (text[i]) {
                case '[':
                    if (text[i + 1] === '[' && text[i + 2] === ']' && text[i + 3] === ']') {
                        $scope.groups.push(i);
                        i = i + 3;
                    } break;
            }
        }
        if (length < $scope.groups.length)
            for (var i = 0; i < $scope.groups.length - length; i++) {
                $scope.question.GroupChoices.push({
                    "groupChoiceId": "",
                    "choices": [{ "choiceId": "", "description": "", "selected": true }]
                });
                $scope.selections.push({ "choiceId": "", "description": "", "selected": false });
            }
        else
            for (var i = 0; i < length - $scope.groups.length; i++) {
                $scope.question.GroupChoices.splice(-1, 1);
                $scope.selections.splice({ "choiceId": "", "description": "", "selected": false }, 1);
            }
    };
    $scope.VerifyDT = function () {
        var drops = $(".dropzone.drop");
        for (var i = 0; i < drops.length; i++)
            if (drops[i].children.length != 0)
                $scope.question.GroupChoices[i].choice = drops[i].children[0].innerHTML;
            else
                $scope.question.GroupChoices[i].choice = "";
        var cont = 0;
        for (var i = 0; i < $scope.question.GroupChoices.length; i++)
            if ($scope.question.GroupChoices[i].choice.trim() === $scope.question.GroupChoices[i].choices[0].description)
                cont++;
        $scope.preview.score = (cont / $scope.question.GroupChoices.length * $scope.question.value).toFixed(2);
        $scope.preview.feedback = ($scope.preview.score === 0) ? $scope.question.feedbackLow : ($scope.preview.score == $scope.question.value) ? $scope.question.feedbackHigh : $scope.question.feedbackMedium;
        $scope.preview.state = 3;
    };

    //DI
    $scope.AddInputsSubImagens = function () {
        $scope.question.subImagens.push({ "subImageId": "", "imageRoute": "", "x": 0.00, "y": 0.00, "w": 0.00, "h": 0.00, "a": 0 });
    };
    $scope.AddInputsSubInputs = function () {
        $scope.question.subInputs.push({ "subImageId": "", "imageRoute": "", "x": 0.00, "y": 0.00, "w": 0.00, "h": 0.00, "a": 0 });
    };

    $scope.SetValues = function (index) {
        $scope.question.subImagens[index].x = Number(document.getElementsByName("X-" + (index + 1))[0].value);
        $scope.question.subImagens[index].y = Number(document.getElementsByName("Y-" + (index + 1))[0].value);
        $scope.question.subImagens[index].w = Number(document.getElementsByName("W-" + (index + 1))[0].value);
        $scope.question.subImagens[index].h = Number(document.getElementsByName("H-" + (index + 1))[0].value);
    }
    $scope.SetValuesInputs = function (index) {
        $scope.question.subInputs[index].x = Number(document.getElementsByName("X-" + (index + 1))[0].value);
        $scope.question.subInputs[index].y = Number(document.getElementsByName("Y-" + (index + 1))[0].value);
        $scope.question.subInputs[index].w = Number(document.getElementsByName("W-" + (index + 1))[0].value);
        $scope.question.subInputs[index].h = Number(document.getElementsByName("H-" + (index + 1))[0].value);
    }

    $scope.DeleteInputsSubImagens = function (index) {
        $scope.question.subImagens.splice(index, 1);
    };

    $scope.DeleteInputsSubInputs = function (index) {
        $scope.question.subInputs.splice(index, 1);
    };
    $scope.VerifyDI = function () {
        for (var i = 1; i <= $scope.question.subImagens.length; i++) {
            if ($("#photo-" + i + "-preview")[0].innerHTML == "")
                $scope.question.subImagens[i - 1].select = -1;
            else
                $scope.question.subImagens[i - 1].select = $("#photo-" + i + "-preview")[0].id.split("-")[1];
        }
        var cont = 0;
        for (var i = 1; i <= $scope.question.subImagens.length; i++) {
            var drop = document.getElementById("photo-" + i + "-preview");
            if (drop.children.length != 0)
                if (drop.children[0].id.split("-")[1] == i)
                    cont++;
        }
        $scope.preview.score = (cont / $scope.question.subImagens.length * $scope.question.value).toFixed(2);
        $scope.preview.feedback = ($scope.preview.score == 0) ? $scope.question.feedbackLow : ($scope.preview.score == $scope.question.value) ? $scope.question.feedbackHigh : $scope.question.feedbackMedium;
        $scope.preview.state = 3;
    };

    //IE
    $scope.VerifyIE = function () {
        var validanswer = 0;
        var invalidanswer = 0;
        for (var i = 0; i < $scope.question.subInputs.length; i++) {
            var response = $(`#photo-${i + 1}-preview input`).val();
            if (response == $scope.question.subInputs[i].answer) {
                validanswer++;
            } else {
                invalidanswer++;
            }
        }
        if (invalidanswer == 0 && validanswer == $scope.question.subInputs.length) {
            $scope.preview.feedback = $scope.question.feedbackHigh;
            $scope.preview.score = $scope.question.value;
        }
        if (invalidanswer > 0) {
            $scope.preview.feedback = $scope.question.feedbackMedium;
            $scope.preview.score = ($scope.question.value / $scope.question.subInputs.length) * validanswer;
        }

        if (invalidanswer == $scope.question.subInputs.length) {
            $scope.preview.feedback = $scope.question.feedbackLow;
            $scope.preview.score == 0;
        }

        $scope.preview.state = 3;
    };
    $scope.DragMoveListenerEvent = function (event) {
        var target = event.target;
        var idtemp = target.id;
        x = (parseFloat(target.getAttribute('data-x')) || 0) + event.dx,
            y = (parseFloat(target.getAttribute('data-y')) || 0) + event.dy;
        target.style.transform = 'translate(' + x + 'px, ' + y + 'px)';
        target.setAttribute('data-x', x);
        target.setAttribute('data-y', y);
        var lstchars = idtemp.split('-');
        var stringid = lstchars[lstchars.length - 1]
        document.getElementsByName("X-" + stringid)[0].value = x;
        document.getElementsByName("Y-" + stringid)[0].value = y;
        document.getElementsByName("W-" + stringid)[0].value = Math.floor($("#" + idtemp).width()) + 10;
        document.getElementsByName("H-" + stringid)[0].value = Math.floor($("#" + idtemp).height()) + 10;
    }

    //CA
    $scope.VerifyVariables = function (char) {
        for (var i = 0; i < $scope.question.variables.length; i++)
            if ($scope.question.variables[i].name == char)
                return true;
        return false;
    };
    $scope.AnalizeCA = function () {
        var length = $scope.question.variables.length;
        var text = $scope.question.description;
        $scope.question.variables = [];
        for (var i = 0; i < text.length - 2; i++) {
            switch (text[i]) {
                case '{':
                    if (text[i + 2] == '}') {
                        if (text[i + 1].match(/[A-Z]/i))
                            if (!$scope.VerifyVariables(text[i + 1]))
                                $scope.question.variables.push({ name: text[i + 1], min: "0.00", max: "0.00" });
                            else
                                text = text.substring(0, i) + text.substring(i + 3, text.length);
                        i = i + 2;
                    } break;
            }
        }
        $scope.question.description = text;
    };
    $scope.RefreshNumberCA = function (index, m) {
        var value = 0;
        if (m == 0)
            value = $scope.question.variables[index].min;
        else
            value = $scope.question.variables[index].max;
        if (isNaN(value))
            value = "0.00";
        else
            value = Number(value).toFixed(2);
        if (m == 0)
            $scope.question.variables[index].min = value;
        else
            $scope.question.variables[index].max = value;
        $scope.apply;
    };
    $scope.multiple = false;
    $scope.VerifyMultple = function () {
        for (var t = 0; t < $scope.question.alternativesCalc.length; t++)
            if ($scope.question.alternativesCalc[t].elegido)
                return true;
        return false;
    };
    $scope.VerifyCalification = function () {
        for (var t = 0; t < $scope.question.alternativesCalc.length; t++)
            if ($scope.question.alternativesCalc[t].calification == "100")
                return true;
        return false;
    };
    function getRandomArbitrary(min, max) {
        return Math.random() * (max - min) + min;
    }
    $scope.VerifyFormula = function (index) {
        for (var i = 0; i < $scope.question.variables.length; i++)
            $scope.question.variables[i].value = getRandomArbitrary(Number($scope.question.variables[i].min), Number($scope.question.variables[i].max));
        var exp = $scope.question.alternativesCalc[index].formula;
        for (var i = 0; i < $scope.question.variables.length; i++)
            exp = exp.replace(new RegExp('{' + $scope.question.variables[i].name + '}', 'g'), $scope.question.variables[i].value);
        var result = "";
        try {
            result = math.eval(exp);
        }
        catch (err) { }
        if (result.length != 0)
            $scope.question.alternativesCalc[index].valid = true;
        else
            $scope.question.alternativesCalc[index].valid = false;
    };
    $scope.VerifyError = function (index) {
        if (isNaN($scope.question.alternativesCalc[index].error))
            $scope.question.alternativesCalc[index].error = "0";
        if ($scope.question.alternativesCalc[index].error < "0")
            $scope.question.alternativesCalc[index].error = "0";
        $scope.apply;
    };
    $scope.VerifyCount = function () {
        if (isNaN($scope.question.count))
            $scope.question.count = 2;
        if ($scope.question.count > 9)
            $scope.question.count = 9;
        if ($scope.question.count < 1)
            $scope.question.count = 1;
        $scope.apply;
    };
    $scope.DeleteAlternativeCalc = function (indexformulas) {
        $scope.question.alternativesCalc.splice(indexformulas, 1);
        if ($scope.question.alternativesCalc.length == 1)
            $scope.question.alternativesCalc[0].calification = "100";
    }
    $scope.AddAlternativeCalc = function () {
        $scope.question.alternativesCalc.push({ "calculadaId": "", "questionId": "", "formula": "0", "calification": "0", "error": "0", "elegido": true });
    };
    $scope.VerifyCA = function () {
        if ($scope.question.alternativesCalc.length == 1) {
            if ($scope.preview.answer >= (Number($scope.question.alternativesCalc[0].value) - Number($scope.question.alternativesCalc[0].error)) &&
                $scope.preview.answer <= (Number($scope.question.alternativesCalc[0].value) + Number($scope.question.alternativesCalc[0].error))) {
                $scope.preview.feedback = $scope.question.feedbackHigh;
                $scope.preview.score = $scope.question.value;
                return;
            }
            $scope.preview.feedback = $scope.question.feedbackLow;
            $scope.preview.score = "0.00";
        }
        else {
            if ($scope.preview.option != -1)
                $scope.preview.score = $scope.question.alternativesCalc[$scope.preview.option].calification;
            else
                $scope.preview.score = 0;
            $scope.preview.score = ($scope.preview.score / 100 * $scope.question.value).toFixed(2);
            $scope.preview.feedback = ($scope.preview.score == 0) ? $scope.question.feedbackLow : ($scope.preview.score == $scope.question.value) ? $scope.question.feedbackHigh : $scope.question.feedbackMedium;
        }
    };

    //score
    $scope.RefreshScore = function () {
        if ($("#value").length == 0)
            return;
        if (isNaN(Number($("#value").val()))) {
            $scope.question.value = "0.00";
        }
        else
            if (Number($("#value").val()) > 100)
                $scope.question.value = "100.00";
            else
                $scope.question.value = Number($scope.question.value.toString()).toFixed(2);
        $scope.apply;
    };

    //load exam detail
    $http.get("/web/Evaluations/GetExamDetail", {
        params: { "e": $scope.ExamId }
    }).then(function (result) {
        $scope.Examen = result.data;
    }).catch(function (result) {
    });

    //load questions
    $http.get("/web/Evaluations/ListQuestions", {
        params: { "e": $scope.ExamId }
    }).then(function (result) {
        $scope.ListQuestions = result.data;
        if (result.data == null) {
            $scope.ListQuestions = [];
            return;
        }
        for (var i = 0; i < result.data.length; i++)
            $scope.totalPoints += result.data[i].value;
        $scope.totalPoints = $scope.totalPoints.toFixed(2);
    }).catch(function (result) { });

    //delete question
    $scope.Delete = function (item, Title1, Title2, Title3, Message1, Message2, Message3, Button, ButtonCancel) {
        swal({
            title: Title1,
            text: Message1,
            type: "warning",
            showCancelButton: true,
            confirmButtonColor: "#DD6B55",
            confirmButtonText: Button,
            cancelButtonText: ButtonCancel,
            closeOnConfirm: true
        }, function (isconfirm) {
            if (isconfirm) {
                $http.get("/web/Evaluations/DeleteQuestion", {
                    params: { "q": item.questionId }
                }).then(function (text) {
                    if (text.data.type == "Success") {
                        swal({
                            title: Title2,
                            text: Message2,
                            type: "success",
                            showCancelButton: false,
                            confirmButtonColor: "#66BB6A",
                            confirmButtonText: Button,
                            cancelButtonText: ButtonCancel,
                            closeOnConfirm: true
                        });

                        $http.get("/web/Evaluations/ListQuestions", {
                            params: { "e": $scope.ExamId }
                        }).then(function (result) {
                            $scope.apply;
                            $scope.ListQuestions = result.data;
                            $scope.ClearFields();
                            $scope.totalPoints = 0;
                            for (var i = 0; i < result.data.length; i++)
                                $scope.totalPoints += result.data[i].value;
                            $scope.totalPoints = $scope.totalPoints.toFixed(2);
                        }).catch(function (result) {
                            $scope.apply;
                            $scope.ListQuestions = result;
                            $scope.ClearFields();
                        });
                    }
                    else {
                        swal({
                            title: text.data.title,
                            text: text.data.body,
                            type: "error",
                            showCancelButton: false,
                            confirmButtonColor: "#EF5350",
                            confirmButtonText: text.cancel,
                            closeOnConfirm: true
                        });
                        $scope.ClearFields();
                    }
                }).catch(function (result) {
                    swal({
                        title: Title3,
                        text: Message3,
                        type: "error",
                        showCancelButton: true,
                        confirmButtonColor: "#EF5350",
                        confirmButtonText: Button,
                        cancelButtonText: ButtonCancel,
                        closeOnConfirm: true
                    });
                    $scope.ClearFields();
                });
            }
        });
    }

    //clear question
    $scope.ClearFields = function () {
        if ($scope.question === undefined) {
            $scope.question = {};
        }
        $scope.question.QuestionId = null;
        $scope.question.imageRoute = "";
        $scope.question.type = "";
        $scope.question.description = "";
        $scope.question.optionvisbles = false;
        $scope.question.value = 0;
        $scope.optionSelected = -1;
        $scope.optionsChecked = [];
        angular.forEach($scope.question.alternatives,
            function (value, key) {
                value.isValid = false;
                value.label = "";
            });
    }

    //init
    $scope.CrearVistaPregunta = function () {
        if ($scope.question.type === 'MC') {
            $scope.question.alternatives.push({ "alternativeId": "", "isValid": false, "description": "" });
            $scope.question.alternatives.push({ "alternativeId": "", "isValid": false, "description": "" });
        }
        if ($scope.question.type === 'SC') {
            $scope.question.alternatives.push({ "alternativeId": "", "isValid": false, "description": "", deleteFile: false, file: undefined, percentage: 50 });
            $scope.question.alternatives.push({ "alternativeId": "", "isValid": false, "description": "", deleteFile: false, file: undefined, percentage: 50 });
        }
        if ($scope.question.type === 'TF') {
            $scope.optionSelected = 0;
            $scope.question.alternatives.push({ "alternativeId": "", "isValid": true, "description": "true" });
            $scope.question.alternatives.push({ "alternativeId": "", "isValid": false, "description": "false" });
        }
        if ($scope.question.type === 'PA') {
            $scope.question.subQuestions.push({ "SubQuestionId": "", "description": "", "answer": "", "isDistractor": "" });
            $scope.question.subQuestions.push({ "SubQuestionId": "", "description": "", "answer": "", "isDistractor": "" });
        }
        if ($scope.question.type === 'NU') {
            $scope.question.numbers.push({ "NumberId": "", "answer": "0.00", "error": "0.00" });
        }
        if ($scope.question.type === 'CA') {
            $scope.question.format = "Decimales";
            $scope.question.alternativesCalc.push({ "calculadaId": "", "questionId": "", "formula": "0", "calification": "100", "error": "0", "elegido": true });
            $scope.question.alternativesCalc.push({ "calculadaId": "", "questionId": "", "formula": "0", "calification": "0", "error": "0", "elegido": true });
        }
        if ($scope.question.type === 'LW') {
            $scope.question.GroupChoices = [];
        }
        if ($scope.question.type === 'DT') {
            $scope.question.variables = [];
        }
        if ($scope.question.type === 'DI') {
            $scope.question.subImagens.push({ "subImageId": "", "imageRoute": "", "x": 0.00, "y": 0.00, "w": 0.00, "h": 0.00, "a": 0.00 });
            $scope.question.subImagens.push({ "subImageId": "", "imageRoute": "", "x": 0.00, "y": 0.00, "w": 0.00, "h": 0.00, "a": 0.00 });
            try {
                document.getElementById("photo").src = "";
                document.getElementById("photo").style.height = "";
                document.getElementById("photo").style.width = "100%";
                document.getElementById("photo").style.transform = "";
            } catch (err) { }
        }
        if ($scope.question.type === 'IE') {
            $scope.question.subInputs.push({ "subInputId": "", "answer": "", "x": 0.00, "y": 0.00, "w": 0.00, "h": 0.00, "a": 0.00 });
            $scope.question.subInputs.push({ "subInputId": "", "answer": "", "x": 0.00, "y": 0.00, "w": 0.00, "h": 0.00, "a": 0.00 });
            try {
                document.getElementById("photo").src = "";
                document.getElementById("photo").style.height = "";
                document.getElementById("photo").style.width = "100%";
                document.getElementById("photo").style.transform = "";
            } catch (err) { }
        }
    };

    //fill question
    $scope.FillFields = function (idquestion) {
        $scope.SavingExam = true;
        $scope.CrearVistaPregunta();
        $http.get("/web/Evaluations/GetQuestion", {
            params: { "q": idquestion }
        }).then(function (result) {
            $scope.question.QuestionId = result.data.questionId;
            $scope.question.value = result.data.value.toFixed(2);
            $scope.question.type = result.data.type;
            $scope.question.ExamId = result.data.examId;
            $scope.question.imageRoute = result.data.imageRoute;
            $scope.question.w = result.data.w;
            $scope.question.h = result.data.h;
            $scope.question.a = result.data.a;
            $scope.question.feedbackHigh = result.data.feedbackHigh;
            $scope.question.file = result.data.imageRoute;
            $scope.question.fileVal = result.data.imageRoute;
            $scope.question.feedbackMedium = result.data.feedbackMedium;
            $scope.question.feedbackLow = result.data.feedbackLow;

            setTimeout(function () {
                $($("textarea[name*='Feedback0']")[0]).summernote('code', result.data.feedbackLow);
                $($("textarea[name*='Feedback1']")[0]).summernote('code', result.data.feedbackMedium);
                $($("textarea[name*='Feedback2']")[0]).summernote('code', result.data.feedbackHigh);
                $($("#Description")[0]).summernote('code', result.data.description);
            }, 1);

            $scope.question.alternatives = result.data.alternatives;
            $scope.question.subQuestions = result.data.subQuestions;
            $scope.question.numbers = result.data.numbers;
            $scope.question.duration = result.data.duration;
            $scope.question.GroupChoices = result.data.groupChoices;
            $scope.question.subImagens = result.data.subImagens;
            $scope.question.subInputs = result.data.subInputs;
            $scope.question.format = result.data.format;
            $scope.question.count = result.data.count;
            $scope.question.alternativesCalc = result.data.alternativesCalculated;
            $scope.question.variables = result.data.variables;
            $scope.question.rubricType = result.data.rubricType;
            $scope.question.rubrics = result.data.rubrics;
            $scope.question.fileNeeded = result.data.imageRoute != null && result.data.imageRoute != "";
            $scope.validRubric = true;
            //imagen
            if ($scope.question.imageRoute != null && $scope.question.imageRoute != "") {
                var name = $scope.question.imageRoute.toLowerCase();
                var lastDot = name.lastIndexOf('.');

                var fileName = name.substring(0, lastDot);
                var ext = name.substring(lastDot + 1);
                $scope.question.isImage = (ext == "tif" || ext == "jpeg" || ext == "jpg" || ext == "gif" || ext == "png");
            }
            //
            if ($scope.question.type == "MC") {
                for (var i = 0; i < $scope.question.alternatives.length; i++) {
                    if ($scope.question.alternatives[i].isValid == true) {
                        $scope.optionsChecked.push(i);
                        $scope.question.alternatives[i].validpercentage = true;
                        $scope.question.alternatives[i].percentage = $scope.question.alternatives[i].percentage != "" && $scope.question.alternatives[i].percentage != undefined ? $scope.question.alternatives[i].percentage.toString() : '0';
                    } else {
                        $scope.question.alternatives[i].percentage = $scope.question.alternatives[i].percentage != "" && $scope.question.alternatives[i].percentage != undefined ? $scope.question.alternatives[i].percentage.toString() : '0';
                    }
                }
                $scope.AllValid();
            }
            if ($scope.question.type == "SC")
                for (var i = 0; i < $scope.question.alternatives.length; i++) {
                    if ($scope.question.alternatives[i].isValid == true) {
                        $scope.optionSelected = i;
                    }
                    if ($scope.question.alternatives[i].image != null) {
                        $scope.question.alternatives[i].imageUrl = `${window.location.origin}/archivos/${$scope.question.alternatives[i].image}`;
                    }
                }
            if ($scope.question.type == "TF")
                for (var i = 0; i < $scope.question.alternatives.length; i++)
                    if ($scope.question.alternatives[i].isValid == true) {
                        $scope.optionSelected = i;
                    }
            if ($scope.question.type == "NU")
                for (var i = 0; i < $scope.question.numbers.length; i++) {
                    $scope.question.numbers[i].answer = $scope.question.numbers[i].answer.toFixed(2);
                    $scope.question.numbers[i].error = $scope.question.numbers[i].error.toFixed(2);
                }

            if ($scope.question.type == "LW") {
                for (var i = 0; i < $scope.question.GroupChoices.length; i++)
                    for (var j = 0; j < $scope.question.GroupChoices[i].choices.length; j++)
                        if ($scope.question.GroupChoices[i].choices[j].selected)
                            $scope.selections.push($scope.question.GroupChoices[i].choices[j]);

                $scope.groups = [];
                for (var i = 0; i < $scope.question.GroupChoices.length; i++)
                    $scope.groups.push(0);
            }
            if ($scope.question.type == "DT") {
                $scope.groups = [];
                for (var i = 0; i < $scope.question.GroupChoices.length; i++)
                    $scope.groups.push(0);
            }
            if ($scope.question.type == "DI") {
                setTimeout(function () {
                    for (var i = 0; i < $scope.question.subImagens.length; i++) {
                        var constant = $("#images")[0].getBoundingClientRect().height / $scope.question.h;
                        $scope.question.subImagens[i].x *= constant;
                        $scope.question.subImagens[i].y *= constant;
                        $scope.question.subImagens[i].h *= constant;
                        $scope.question.subImagens[i].w *= constant;
                        $("[name*='X']")[i].value = $scope.question.subImagens[i].x;
                        $("[name*='Y']")[i].value = $scope.question.subImagens[i].y;
                        $("[name*='W']")[i].value = $scope.question.subImagens[i].w;
                        $("[name*='H']")[i].value = $scope.question.subImagens[i].h;
                        $("#photo-" + (i + 1))[0].style.transform = "translate(" + $scope.question.subImagens[i].x + "px, " + $scope.question.subImagens[i].y + "px)";
                        $("#photo-" + (i + 1))[0].style.width = $scope.question.subImagens[i].w + "px";
                        $("#photo-" + (i + 1))[0].style.height = $scope.question.subImagens[i].h + "px";
                        document.getElementById("photo-" + (i + 1)).setAttribute("data-y", $scope.question.subImagens[i].y)
                        document.getElementById("photo-" + (i + 1)).setAttribute("data-x", $scope.question.subImagens[i].x)
                    }
                }, 3000);
            }

            if ($scope.question.type == "IE") {
                setTimeout(function () {
                    for (var i = 0; i < $scope.question.subInputs.length; i++) {
                        var constant = $("#images")[0].getBoundingClientRect().height / $scope.question.h;
                        $scope.question.subInputs[i].x *= constant;
                        $scope.question.subInputs[i].y *= constant;
                        $scope.question.subInputs[i].h *= constant;
                        $scope.question.subInputs[i].w *= constant;
                        $("[name*='X']")[i].value = $scope.question.subInputs[i].x;
                        $("[name*='Y']")[i].value = $scope.question.subInputs[i].y;
                        $("[name*='W']")[i].value = $scope.question.subInputs[i].w;
                        $("[name*='H']")[i].value = $scope.question.subInputs[i].h;
                        $("#photo-" + (i + 1))[0].style.transform = "translate(" + $scope.question.subInputs[i].x + "px, " + $scope.question.subInputs[i].y + "px)";
                        $("#photo-" + (i + 1))[0].style.width = $scope.question.subInputs[i].w + "px";
                        $("#photo-" + (i + 1))[0].style.height = $scope.question.subInputs[i].h + "px";
                        document.getElementById("photo-" + (i + 1)).setAttribute("data-y", $scope.question.subInputs[i].y)
                        document.getElementById("photo-" + (i + 1)).setAttribute("data-x", $scope.question.subInputs[i].x)
                    }
                }, 3000);
            }

            $scope.question.description = result.data.description;
            $scope.SavingExam = false;
            $scope.RefreshScore();
        }).catch(function (result) {
            $scope.question = {};
        }).finally(function () {
        });
    };
    $scope.IsPreviewChecked = function (index) {
        var found = jQuery.inArray(index, $scope.preview.checkeds);
        if (found < 0) return false;
        return true;
    };
    $scope.previewchecked = function (index, answ) {
        var negatives = 0;
        var correctanswers = 0;
        angular.forEach($scope.question.alternatives,
            function (value, key) {
                if (value.percentage < 0) {
                    negatives++;
                }
                if (value.isValid) {
                    correctanswers++;
                }
            });
        $scope.deleteIndexArray(index);
    };
    $scope.deleteIndexArray = function (index) {
        //if ($scope.question.alternatives[index].isChecked) {
            var found = jQuery.inArray(index, $scope.preview.checkeds);
            if (found < 0)
                $scope.preview.checkeds.push(index);
            else
                $scope.preview.checkeds.splice(found, 1);
        //} else {
        //    var found2 = jQuery.inArray(index, $scope.preview.checkeds);
        //    if (found2 != -1)
        //        $scope.preview.checkeds.splice(found2, 1);
        //}
    };

    $scope.alertOnPreview = function (modal, title, infor, ok, cancel, di) {
        $scope.preview.state = 0;
        $scope.apply;
        //imagen
        if ($scope.question.imageRoute != null && $scope.question.imageRoute != "") {
            var name = $scope.question.imageRoute.toLowerCase();
            var lastDot = name.lastIndexOf('.');

            var fileName = name.substring(0, lastDot);
            var ext = name.substring(lastDot + 1);
            $scope.question.isImage = (ext == "tif" || ext == "jpeg" || ext == "jpg" || ext == "gif" || ext == "png");
        }

        var back = function () {
            swal({
                title: "",
                text: infor,
                type: "warning",
                showCancelButton: true,
                confirmButtonColor: "#EF5350",
                confirmButtonText: ok,
                cancelButtonText: cancel,
                closeOnConfirm: false
            });
            $scope.preview = [];
            return;
        };
        if ($(".input-validation-error").length > 0)
            back();
        else {
            $scope.preview.value = Number($scope.question.value.toString()).toFixed(2);
            $scope.preview.feedback = "";
            $scope.preview.selected = -1;
            if ($scope.question.type == "MC") {
                $scope.preview.checkeds = [];
                for (var i = 0; i < $scope.question.alternatives.length; i++) {
                    $scope.question.alternatives[i].isChecked = false;
                }
            }
            if ($scope.question.type == "DT") {
                if ($scope.question.GroupChoices.length == 0) {
                    back();
                    return;
                }
            }
            if ($scope.question.type == "PA") {
                $scope.preview.subquestions = [];
                for (var i = 0; i < $scope.question.subQuestions.length; i++) {
                    $scope.preview.subquestions.push({
                        "index": i,
                        "description": $scope.question.subQuestions[i].description,
                        "Answer": $scope.question.subQuestions[i].answer,
                        "isDistractor": $scope.question.subQuestions[i].isDistractor
                    })
                }
                function shuffle(a) {
                    var j, x, i;
                    for (i = a.length - 1; i > 0; i--) {
                        j = Math.floor(Math.random() * (i + 1));
                        x = a[i];
                        a[i] = a[j];
                        a[j] = x;
                    }
                    return a;
                }
                $scope.preview.subquestions = shuffle($scope.preview.subquestions);
                $scope.preview.options = [];
                for (var i = 0; i < $scope.question.subQuestions.length; i++)
                    $scope.preview.options.push(i);
            }
            if ($scope.question.type == "LW" || $scope.question.type == "DT") {
                $scope.GenerateFields();
                for (var i = 0; i < $scope.question.GroupChoices.length; i++)
                    $scope.question.GroupChoices[i].Choice = null;
            }
            if ($scope.question.type == "DI") {
                $scope.question.w = document.getElementById("photo").getBoundingClientRect().width;
                $scope.question.h = document.getElementById("photo").getBoundingClientRect().height;
                $scope.question.a = 0;
                $scope.rows = Math.ceil($scope.question.subImagens.length / 4);
                for (var i = 0; i < $scope.question.subImagens.length; i++) {
                    $scope.question.subImagens[i].x = $("[name*='X']")[i].value;
                    $scope.question.subImagens[i].y = $("[name*='Y']")[i].value;
                    $scope.question.subImagens[i].w = Math.floor($("#photo-" + (i + 1)).width() + 10);
                    $scope.question.subImagens[i].h = Math.floor($("#photo-" + (i + 1)).height() + 10);
                    $scope.question.subImagens[i].a = 0;
                }
                var state = true;
                for (var i = 1; i <= $scope.question.subImagens.length; i++) {
                    var pos = document.getElementById("photo-" + i).style.transform.split(")")[0].split("(")[1].replace("px", "").replace("px", "").replace(" ", "").split(",");
                    var x = Number(pos[0]);
                    var y = Number(pos[1]);
                    var w = document.getElementById("photo-" + i).offsetWidth;
                    var h = document.getElementById("photo-" + i).offsetHeight;
                    for (var j = i + 1; j <= $scope.question.subImagens.length; j++) {
                        var pos2 = document.getElementById("photo-" + j).style.transform.split(")")[0].split("(")[1].replace("px", "").replace("px", "").replace(" ", "").split(",");
                        var x2 = Number(pos2[0]);
                        var y2 = Number(pos2[1]);
                        var w2 = document.getElementById("photo-" + j).offsetWidth;
                        var h2 = document.getElementById("photo-" + j).offsetHeight;
                        if ((x <= x2 && x + w >= x2 && y <= y2 && y + h >= y2) || (x2 <= x && x2 + w >= x && y2 <= y && y2 + h >= y))
                            state = false;
                        if ((x <= x2 && x + w >= x2 && y >= y2 && y <= y2 + h) || (x2 <= x && x2 + w >= x && y2 >= y && y2 <= h + y))
                            state = false;
                    }
                }
                if (!state) {
                    swal({
                        title: "",
                        text: di,
                        type: "warning",
                        showCancelButton: true,
                        confirmButtonColor: "#EF5350",
                        confirmButtonText: ok,
                        cancelButtonText: cancel,
                        closeOnConfirm: false
                    });
                    return;
                }
            }
            if ($scope.question.type == "IE") {
                $scope.question.w = document.getElementById("photo").getBoundingClientRect().width;
                $scope.question.h = document.getElementById("photo").getBoundingClientRect().height;
                $scope.question.a = 0;
                $scope.rows = Math.ceil($scope.question.subInputs.length / 4);
                for (var i = 0; i < $scope.question.subInputs.length; i++) {
                    $scope.question.subInputs[i].x = $("[name*='X']")[i].value;
                    $scope.question.subInputs[i].y = $("[name*='Y']")[i].value;
                    $scope.question.subInputs[i].w = Math.floor($("#photo-" + (i + 1)).width() + 10);
                    $scope.question.subInputs[i].h = Math.floor($("#photo-" + (i + 1)).height() + 10);
                    $scope.question.subInputs[i].a = 0;
                }
                var state = true;
                for (var i = 1; i <= $scope.question.subInputs.length; i++) {
                    var pos = document.getElementById("photo-" + i).style.transform.split(")")[0].split("(")[1].replace("px", "").replace("px", "").replace(" ", "").split(",");
                    var x = Number(pos[0]);
                    var y = Number(pos[1]);
                    var w = document.getElementById("photo-" + i).offsetWidth;
                    var h = document.getElementById("photo-" + i).offsetHeight;
                    for (var j = i + 1; j <= $scope.question.subInputs.length; j++) {
                        var pos2 = document.getElementById("photo-" + j).style.transform.split(")")[0].split("(")[1].replace("px", "").replace("px", "").replace(" ", "").split(",");
                        var x2 = Number(pos2[0]);
                        var y2 = Number(pos2[1]);
                        var w2 = document.getElementById("photo-" + j).offsetWidth;
                        var h2 = document.getElementById("photo-" + j).offsetHeight;
                        if ((x <= x2 && x + w >= x2 && y <= y2 && y + h >= y2) || (x2 <= x && x2 + w >= x && y2 <= y && y2 + h >= y))
                            state = false;
                        if ((x <= x2 && x + w >= x2 && y >= y2 && y <= y2 + h) || (x2 <= x && x2 + w >= x && y2 >= y && y2 <= h + y))
                            state = false;
                    }
                }
                if (!state) {
                    swal({
                        title: "",
                        text: di,
                        type: "warning",
                        showCancelButton: true,
                        confirmButtonColor: "#EF5350",
                        confirmButtonText: ok,
                        cancelButtonText: cancel,
                        closeOnConfirm: false
                    });
                    return;
                }
            }
            if ($scope.question.type == "CA") {
                $scope.preview.option = -1;
                $scope.preview.answer = 0;
                $scope.preview.description = $scope.question.description.toString();

                for (var i = 0; i < $scope.question.variables.length; i++) {
                    $scope.question.variables[i].value = getRandomArbitrary(Number($scope.question.variables[i].min), Number($scope.question.variables[i].max)).toFixed($scope.question.count);
                    $scope.preview.description = $scope.preview.description.replace("{" + $scope.question.variables[i].name + "}", "(" + $scope.question.variables[i].name + "=" + $scope.question.variables[i].value + ")");
                }
                for (var i = 0; i < $scope.question.alternativesCalc.length; i++) {
                    if ($scope.question.alternativesCalc[i].calification == '100')
                        $scope.preview.correct = i;
                    var exp = $scope.question.alternativesCalc[i].formula;
                    for (var k = 0; k < $scope.question.variables.length; k++)
                        exp = exp.replace(new RegExp('{' + $scope.question.variables[k].name + '}', 'g'), $scope.question.variables[k].value);
                    exp = math.eval(exp);

                    var input = exp.toString();
                    var output = "";
                    for (var o = 0; o < input.split(" ").length; o++) {
                        var a = input.split(" ")[o];
                        try {
                            a = Number(a);
                            a = a.toFixed($scope.question.count);
                        }
                        catch (err) { }
                        try {
                            if ($scope.question.format == "Decimales")
                                a = Number(a).toFixed($scope.question.count);
                            else
                                a = math.format(Number(a), $scope.question.count);
                        }
                        catch (err) { }
                        if (a == "0.00")
                            output = output;
                        else if (a != "NaN")
                            output = output + a;
                        else {
                            output = output + input.split(" ")[o];
                        }
                    }
                    $scope.question.alternativesCalc[i].value = output;
                    if ($scope.question.format == "Decimales") {
                        try {
                            $scope.question.alternativesCalc[i].value = math.format(exp, $scope.question.count);
                        }
                        catch (err) { }
                        try {
                            $scope.question.alternativesCalc[i].value = exp.toFixed($scope.question.count);
                        }
                        catch (err) { }
                    }
                    else {
                        try {
                            $scope.question.alternativesCalc[i].value = math.format(exp, $scope.question.count);
                        }
                        catch (err) { }
                    }
                }
            }
            $scope.preview.state = 1;
            $('#' + modal).modal({ backdrop: 'static', keyboard: false });
        }
    };
    // preview
    $scope.preview = [];
    $scope.SavingExam = false;
    $scope.SaveQuestion = function (infor, ok, cancel, di) {
        var back = function (errorText) {
            swal({
                title: "",
                text: (errorText != null && errorText != undefined) ? errorText : infor,
                type: "warning",
                showCancelButton: true,
                confirmButtonColor: "#EF5350",
                confirmButtonText: ok,
                cancelButtonText: cancel,
                closeOnConfirm: false
            });
        };
        if ($(".input-validation-error").length > 0) {
            back();
            return;
        }
        if ($scope.question.type == "CA") {
            if ($scope.question.variables.length == 0) {
                back("Se requiere una variable mínimo en el enunciado de la pregunta");
                return;
            }
        }

        if ($scope.question.type == "MC") {
            for (var i = 0; i < $scope.question.alternatives.length; i++) {
                if ($scope.question.alternatives[i].percentage != undefined) {
                    $scope.question.alternatives[i].percentage = $scope.question.alternatives[i].percentage.replace(".", ",");
                }
            }
        }
        if ($scope.question.type == "TF") {
            for (var i = 0; i < $scope.question.alternatives.length; i++)
                if ($scope.optionSelected == i)
                    $scope.question.alternatives[i].isValid = true;
                else
                    $scope.question.alternatives[i].isValid = false;
        }
        if ($scope.question.type == "SC") {
            for (var i = 0; i < $scope.question.alternatives.length; i++)
                if ($scope.optionSelected == i)
                    $scope.question.alternatives[i].isValid = true;
                else
                    $scope.question.alternatives[i].isValid = false;
        }

        if ($scope.question.type == "DT") {
            if ($scope.question.GroupChoices.length == 0) {
                back();
                return;
            }
            for (var i = 0; i < $scope.question.GroupChoices.length; i++)
                for (var j = 0; j < $scope.question.GroupChoices[i].choices.length; j++)
                    if ($scope.selections[i] == j)
                        $scope.question.GroupChoices[i].choices[j].selected = true;
                    else
                        $scope.question.GroupChoices[i].choices[j].selected = false;
        }

        if ($scope.question.type == "DI") {
            $scope.question.w = document.getElementById("photo").getBoundingClientRect().width;
            $scope.question.h = document.getElementById("photo").getBoundingClientRect().height;
            $scope.question.a = 0;
            var constant = $scope.question.h / document.getElementById("images").getBoundingClientRect().height;
            for (var i = 0; i < $scope.question.subImagens.length; i++) {

                if ($scope.question.subImagens[i].x == 0 && $scope.question.subImagens[i].y == 0) {
                    var element = document.getElementById(`photo-${i + 1}`)
                    var translate = element.style.transform;
                    var positions = element.style.transform.split(")")[0].split("(")[1].replace("px", "").replace("px", "").replace(" ", "").split(",");
                    var left = positions[0];
                    var top = positions[1];
                    var x_static = left * constant;
                    var y_static = top * constant;
                    var H = document.getElementById(`photo-${i + 1}`).getBoundingClientRect().width;
                    var W = document.getElementById(`photo-${i + 1}`).getBoundingClientRect().height;
                    $scope.question.subImagens[i].x = x_static;
                    $scope.question.subImagens[i].y = y_static;
                    $scope.question.subImagens[i].w = W;
                    $scope.question.subImagens[i].h = H;
                    $scope.question.subImagens[i].a = 0;
                } else {
                    $scope.question.subImagens[i].x = $("[name*='X']")[i].value;
                    $scope.question.subImagens[i].y = $("[name*='Y']")[i].value;
                    $scope.question.subImagens[i].w = $("[name*='W']")[i].value;
                    $scope.question.subImagens[i].h = $("[name*='H']")[i].value;

                    $scope.question.subImagens[i].a = 0;

                }
            }
            var state = true;
            for (var i = 1; i <= $scope.question.subInputs.length; i++) {
                var pos = document.getElementById("photo-" + i).style.transform.split(")")[0].split("(")[1].replace("px", "").replace("px", "").replace(" ", "").split(",");
                var x = Number(pos[0]);
                var y = Number(pos[1]);
                var w = document.getElementById("photo-" + i).offsetWidth;
                var h = document.getElementById("photo-" + i).offsetHeight;
                for (var j = i + 1; j <= $scope.question.subInputs.length; j++) {
                    var pos2 = document.getElementById("photo-" + j).style.transform.split(")")[0].split("(")[1].replace("px", "").replace("px", "").replace(" ", "").split(",");
                    var x2 = Number(pos2[0]);
                    var y2 = Number(pos2[1]);
                    var w2 = document.getElementById("photo-" + j).offsetWidth;
                    var h2 = document.getElementById("photo-" + j).offsetHeight;
                    if ((x <= x2 && x + w >= x2 && y <= y2 && y + h >= y2) || (x2 <= x && x2 + w >= x && y2 <= y && y2 + h >= y))
                        state = false;
                    if ((x <= x2 && x + w >= x2 && y >= y2 && y <= y2 + h) || (x2 <= x && x2 + w >= x && y2 >= y && y2 <= h + y))
                        state = false;
                }
            }
            if (!state) {
                swal({
                    title: "",
                    text: di,
                    type: "warning",
                    showCancelButton: true,
                    confirmButtonColor: "#EF5350",
                    confirmButtonText: ok,
                    cancelButtonText: cancel,
                    closeOnConfirm: false
                });
                return;
            }
        }

        if ($scope.question.type == "IE") {
            $scope.question.w = document.getElementById("photo").getBoundingClientRect().width;
            $scope.question.h = document.getElementById("photo").getBoundingClientRect().height;
            $scope.question.a = 0;
            var constant = $scope.question.h / document.getElementById("images").getBoundingClientRect().height;
            for (var i = 0; i < $scope.question.subInputs.length; i++) {

                if ($scope.question.subInputs[i].x == 0 && $scope.question.subInputs[i].y == 0) {
                    var element = document.getElementById(`photo-${i + 1}`)
                    var translate = element.style.transform;
                    var positions = element.style.transform.split(")")[0].split("(")[1].replace("px", "").replace("px", "").replace(" ", "").split(",");
                    var left = positions[0];
                    var top = positions[1];
                    var x_static = left * constant;
                    var y_static = top * constant;
                    var H = document.getElementById(`photo-${i + 1}`).getBoundingClientRect().width;
                    var W = document.getElementById(`photo-${i + 1}`).getBoundingClientRect().height;
                    $scope.question.subInputs[i].x = x_static;
                    $scope.question.subInputs[i].y = y_static;
                    $scope.question.subInputs[i].w = W;
                    $scope.question.subInputs[i].h = H;
                    $scope.question.subInputs[i].a = 0;
                } else {
                    $scope.question.subInputs[i].x = $("[name*='X']")[i].value;
                    $scope.question.subInputs[i].y = $("[name*='Y']")[i].value;
                    $scope.question.subInputs[i].w = $("[name*='W']")[i].value;
                    $scope.question.subInputs[i].h = $("[name*='H']")[i].value;

                    $scope.question.subInputs[i].a = 0;

                }
            }

            var state = true;
            for (var i = 1; i <= $scope.question.subInputs.length; i++) {
                var pos = document.getElementById("photo-" + i).style.transform.split(")")[0].split("(")[1].replace("px", "").replace("px", "").replace(" ", "").split(",");
                var x = Number(pos[0]);
                var y = Number(pos[1]);
                var w = document.getElementById("photo-" + i).offsetWidth;
                var h = document.getElementById("photo-" + i).offsetHeight;
                for (var j = i + 1; j <= $scope.question.subInputs.length; j++) {
                    var pos2 = document.getElementById("photo-" + j).style.transform.split(")")[0].split("(")[1].replace("px", "").replace("px", "").replace(" ", "").split(",");
                    var x2 = Number(pos2[0]);
                    var y2 = Number(pos2[1]);
                    var w2 = document.getElementById("photo-" + j).offsetWidth;
                    var h2 = document.getElementById("photo-" + j).offsetHeight;
                    if ((x <= x2 && x + w >= x2 && y <= y2 && y + h >= y2) || (x2 <= x && x2 + w >= x && y2 <= y && y2 + h >= y))
                        state = false;
                    if ((x <= x2 && x + w >= x2 && y >= y2 && y <= y2 + h) || (x2 <= x && x2 + w >= x && y2 >= y && y2 <= h + y))
                        state = false;
                }
            }
            if (!state) {
                swal({
                    title: "",
                    text: di,
                    type: "warning",
                    showCancelButton: true,
                    confirmButtonColor: "#EF5350",
                    confirmButtonText: ok,
                    cancelButtonText: cancel,
                    closeOnConfirm: false
                });
                return;
            }
        }

        $scope.SavingExam = true;

        var numbers = [];
        for (var i = 0; i < $scope.question.numbers.length; i++) {
            var number = {
                numberId: $scope.question.numbers[i].numberId,
                answer: $scope.question.numbers[i].answer.replace('.', ','),
                error: $scope.question.numbers[i].error.replace('.', ','),
            };
            numbers.push(number);
        }

        var subimgs = [];
        for (var i = 0; i < $scope.question.subImagens.length; i++) {
            var img = {
                a: $scope.question.subImagens[i].a,
                h: $scope.question.subImagens[i].h,
                w: $scope.question.subImagens[i].w,
                imageRoute: $scope.question.subImagens[i].imageRoute,
                x: $scope.question.subImagens[i].x.toString().replace(".", ","),
                y: $scope.question.subImagens[i].y.toString().replace(".", ",")
            }
            subimgs.push(img);
        }

        var subinputs = [];
        for (var i = 0; i < $scope.question.subInputs.length; i++) {
            var img = {
                a: $scope.question.subInputs[i].a,
                h: $scope.question.subInputs[i].h.toString().replace(".", ","),
                w: $scope.question.subInputs[i].w.toString().replace(".", ","),
                answer: $scope.question.subInputs[i].answer,
                x: $scope.question.subInputs[i].x.toString().replace(".", ","),
                y: $scope.question.subInputs[i].y.toString().replace(".", ",")
            }
            subinputs.push(img);
        }

        var variables = [];
        for (var i = 0; i < $scope.question.variables.length; i++) {
            var variable = {
                name: $scope.question.variables[i].name,
                min: $scope.question.variables[i].min.replace(".", ","),
                max: $scope.question.variables[i].max.replace(".", ",")
            }
            variables.push(variable);
        }

        var alternatives = [];
        for (var i = 0; i < $scope.question.alternatives.length; i++) {
            var alternative = {
                AlternativeId: $scope.question.alternatives[i].alternativeId,
                IsValid: $scope.question.alternatives[i].isValid,
                Description: $scope.question.alternatives[i].description,
                Percentage: $scope.question.alternatives[i].percentage,
                Image: $scope.question.alternatives[i].file != undefined ? $scope.question.alternatives[i].imageUrl : $scope.question.alternatives[i].image,
                File: $scope.question.alternatives[i].file
            }
            alternatives.push(alternative);
        }

        var _data = {
            viewModel: {
                "QuestionId": $scope.question.QuestionId,
                "Description": $scope.question.description,
                "Value": $scope.question.value.replace(".", ","),
                "Type": $scope.question.type,
                "ExamId": $scope.ExamId,
                "ImageRoute": $scope.question.imageRoute,
                "W": ($("#images").length > 0) ? $("#images")[0].getBoundingClientRect().width.toFixed(3).replace(".", ",") : 0,
                "H": ($("#images").length > 0) ? $("#images")[0].getBoundingClientRect().height.toFixed(3).replace(".", ",") : 0,
                "A": 0,
                "TypeNumber": $scope.question.TypeNumber,
                "FeedbackLow": $scope.question.feedbackLow,
                "FeedbackMedium": $scope.question.feedbackMedium,
                "FeedbackHigh": $scope.question.feedbackHigh,
                "Alternatives": alternatives,
                "SubQuestions": $scope.question.subQuestions,
                "SubInputs": subinputs,
                "Duration": $scope.question.duration,
                "numbers": numbers,
                "GroupChoices": $scope.question.GroupChoices,
                "SubImagens": subimgs,
                "AlternativesCalc": $scope.question.alternativesCalc,
                "Variables": variables,
                "Count": $scope.question.count,
                "Format": $scope.question.format,
                "File": $scope.question.fileVal,
                "FileNeeded": $scope.question.fileNeeded,
                "Rubrics": $scope.question.rubrics,
                "RubricType": $scope.question.rubricType
            }
        };
        var fd = _app.functions.toFormData(_data);

        $http({
            method: 'POST',
            url: '/web/Evaluations/AddQuestion',
            data: fd,
            withCredentials: true,
            headers: { 'Content-Type': undefined },
            transformRequest: angular.identity
        }).then(function (result) {
            if (result.data.type == "Success") {
                var nnegaresuttitle = result.data.title;
                var nnegaresut = result.data.confirmacion;
                $http.get("/web/Evaluations/ListQuestions", {
                    params: { "e": $scope.ExamId }
                }).then(function (result) {
                    $scope.ListQuestions = result.data;
                    $scope.totalPoints = 0;
                    for (var i = 0; i < result.data.length; i++)
                        $scope.totalPoints += result.data[i].value;
                    $scope.totalPoints = $scope.totalPoints.toFixed(2);
                    $scope.apply;
                    swal({
                        title: nnegaresuttitle,
                        text: nnegaresut,
                        type: "success",
                        showCancelButton: false,
                        confirmButtonColor: "#66BB6A",
                        confirmButtonText: "Ok",
                        cancelButtonText: result.data.cancel,
                        closeOnConfirm: false
                    });
                    $scope.SavingExam = false;
                }).catch(function (result) {
                    $scope.SavingExam = false;
                });
                $scope.ClearFields();
            } else if ("Error") {
                swal({
                    title: result.data.title,
                    text: result.data.body,
                    type: "error",
                    showCancelButton: false,
                    confirmButtonColor: "#EF5350",
                    confirmButtonText: result.data.cancel,
                    closeOnConfirm: true
                });
                $scope.SavingExam = false;
            } else {

            }
        }).catch(function (result) {
            $scope.SavingExam = false;
        });
        $scope.question.type = "";
    }

    $scope.resizeInput = function (_this) {
        var valueLength = $(_this).prop('value').length;
        if (valueLength > 0) {
            $(_this).prop('size', valueLength);
        }
    };

    $(".add-question-section").on("change", ".imgInp", function (e) {
        if (e.target.files.length == 0) {
            $scope.question.fileVal == '';
            $("#blah").text('');
        }
        else {
            $scope.question.fileVal = e.target.files[0];
            $("#blah").text(e.target.files[0].name);
            var name = e.target.files[0].name.toLowerCase();
            var lastDot = name.lastIndexOf('.');

            var ext = name.substring(lastDot + 1);
            if (ext == "tif" || ext == "jpeg" || ext == "jpg" || ext == "gif" || ext == "png") {
                $scope.question.isImage = true;
                $scope.question.file = getBase64(e.target.files[0]);
            }
            else {
                $scope.question.isImage = false;
                $scope.question.file = "";
            }
            $scope.question.imageRoute = "";
        }
        setInterval(function () { $scope.$apply(); }, 2);
    });

    function getBase64(file) {
        var reader = new FileReader();
        reader.readAsDataURL(file);
        reader.onload = function () {
            $scope.question.file = reader.result;
        };
        reader.onerror = function (error) {
        };
    };

    $scope.clearFile = function () {
        $scope.fileVal = '';
        setInterval(function () { $scope.$apply(); }, 1);
        $("#blah").text('');
        $(".imgInp").val(null);
        $scope.question.file = null;
        $scope.question.fileVal = null;
        $scope.question.isImage = false;
    };

    $scope.DownloadFile = function (url) {
        window.open(url);
    };

    $scope.NumberToLetter = function (num) {
        return String.fromCharCode(97 + num) + ". ";
    };

    {
        $scope.selectSegment = function (id) {
            $scope.segmentSelectedId = id;
        };

        $scope.addSegment = function () {
            $("#add-segment").modal("show");
        };

        $scope.clearSegment = function () {
            $scope.segment = {
                id: '',
                name: '',
                examId: $scope.ExamId
            };
        };

        $scope.saveSegment = function () {
            $("#add-segment").modal("hide");

            $http({
                method: 'POST',
                url: '/web/evaluations/AddSegment',
                data: _app.functions.toFormData($scope.segment),
                headers: { 'Content-Type': undefined }
            }).then(function (result) {
                if ($scope.segment.id == '') {
                    $scope.segments.push(result.data);
                }
                else {
                    $scope.segments[$scope.segmentIndex].name = result.data.name;
                }
            }).catch(function (result) {
                swal({
                    title: result.data.title,
                    text: result.data.body,
                    type: "error",
                    showCancelButton: false,
                    confirmButtonColor: "#EF5350",
                    confirmButtonText: result.data.cancel,
                    closeOnConfirm: true
                });
            }).finally(function () {
                $scope.clearSegment();
            });
        };

        $scope.loadSegments = function () {
            $http.get("/web/Evaluations/ListSegments", {
                params: { "e": $scope.ExamId }
            }).then(function (result) {
                $scope.segments = result.data;
            }).catch(function (result) {
                $scope.segments = [];
            });
        };

        $scope.editSegment = function (segment, index) {
            $scope.segmentIndex = index;
            $scope.segment = {
                id: segment.id,
                name: segment.name,
                examId: segment.examId
            };
            $("#add-segment").modal("show");
        };

        $scope.deleteSegment = function (id, index) {
            $http.post(`/web/Evaluations/DeleteSegment/${id}`).then(function (result) {
                $scope.segments.splice(index, 1);
                $scope.clearSegment();
            }).catch(function (result) {
                swal({
                    title: result.data.title,
                    text: result.data.body,
                    type: "error",
                    showCancelButton: false,
                    confirmButtonColor: "#EF5350",
                    confirmButtonText: result.data.cancel,
                    closeOnConfirm: true
                });
            });
        };

        $scope.selectQuestions = function (question) {
            if ($scope.segmentSelectedId == '') return;
            let index = $scope.selectedQuestions.indexOf(question.questionId);
            if (index > -1) {
                $scope.selectedQuestions.splice(index, 1);
                if (question.examSegmentId == null) {
                    question.examSegmentId = $scope.segmentSelectedId;
                }
                else {
                    question.examSegmentId = null;
                }
            }
            else {
                $scope.selectedQuestions.push(question.questionId);
                if (question.examSegmentId == null) {
                    question.examSegmentId = $scope.segmentSelectedId;
                }
                else {
                    question.examSegmentId = null;
                }
            }
        };

        $scope.undoChanges = function () {
            $http.get("/web/Evaluations/ListQuestions", {
                params: { "e": $scope.ExamId }
            }).then(function (result) {
                $scope.ListQuestions = result.data;
                $scope.selectedQuestions = [];
            }).catch(function (result) {
            });
        };

        $scope.linkQuestions = function () {
            var data = {
                list: $scope.selectedQuestions,
                segmentId: $scope.segmentSelectedId
            };
            $http({
                method: 'POST',
                url: '/web/evaluations/LinkQuestions',
                data: _app.functions.toFormData(data),
                headers: { 'Content-Type': undefined }
            }).then(function (result) {
            }).catch(function (result) {
                swal({
                    title: result.data.title,
                    text: result.data.body,
                    type: "error",
                    showCancelButton: false,
                    confirmButtonColor: "#EF5350",
                    confirmButtonText: result.data.cancel,
                    closeOnConfirm: true
                });
            }).finally(function () {
                $scope.selectedQuestions = [];
                $http.get("/web/Evaluations/ListQuestions", {
                    params: { "e": $scope.ExamId }
                }).then(function (result) {
                    $scope.ListQuestions = result.data;
                }).catch(function (result) {
                    $scope.ListQuestions = [];
                });
            });
        };

        $scope.segment = { id: '', name: '', examId: $scope.ExamId };
        $scope.segments = [];
        $scope.segmentIndex = 0;
        $scope.segmentSelectedId = '';
        $scope.selectedQuestions = [];
        $scope.loadSegments();
    }

    //import questions
    {
        $scope.import = {
            filters: {
                type: '',
                termId: '',
                examId: '',
                description: '',
                sectionId: $scope.SectionId
            },
            data: {
                terms: [],
                types: [],
                exams: [],
                sections: []
            },
            selected: [],
            result: []
        };

        $scope.loadData = function () {
            $http.get("/web/evaluations/periodos", {
            }).then(function (result) {
                $scope.import.data.terms = result.data;
            }).catch(function (result) {
                $scope.import.data.terms = [];
            });
            $http.get("/web/evaluations/tipos-pregunta/get", {
            }).then(function (result) {
                $scope.import.data.types = result.data;
            }).catch(function (result) {
                $scope.import.data.types = [];
            });
        };

        $scope.searchExams = function () {
            $http.get("/web/evaluations/buscar-examenes/get", {
                params: {
                    "examId": $scope.ExamId,
                    "termId": $scope.import.filters.termId,
                }
            }).then(function (result) {
                $scope.import.data.exams = result.data;
            }).catch(function (result) {
                $scope.import.data.exams = [];
            });
        };

        $scope.searchQuestions = function () {
            $http.get("/web/evaluations/buscar-preguntas/get", {
                params: {
                    "examId": $scope.ExamId,
                    "type": $scope.import.filters.type,
                    "termId": $scope.import.filters.termId,
                    "examId2": $scope.import.filters.examId,
                    "sectionId": $scope.import.filters.sectionId,
                    "description": $scope.import.filters.description
                }
            }).then(function (result) {
                $scope.import.result = result.data;
                $scope.import.selected = [];

                for (var i = 0; i < $scope.import.result.length; i++) {
                    if ($scope.import.result[i].imageRoute != null && $scope.import.result[i].imageRoute != "") {
                        var name = $scope.import.result[i].imageRoute.toLowerCase();
                        var lastDot = name.lastIndexOf('.');

                        var fileName = name.substring(0, lastDot);
                        var ext = name.substring(lastDot + 1);
                        $scope.import.result[i].isImage = (ext == "tif" || ext == "jpeg" || ext == "jpg" || ext == "gif" || ext == "png");
                    }
                    //
                    if ($scope.import.result[i].type === "PA") {
                        $scope.import.result[i].subquestions = [];
                        for (var k = 0; k < $scope.import.result[i].subQuestions.length; k++) {
                            $scope.import.result[i].subquestions.push({
                                "index": k,
                                "description": "",
                                "Answer": $scope.import.result[i].subQuestions[k].answer,
                                "isDistractor": $scope.import.result[i].subQuestions[k].isDistractor,
                                "selected": ""
                            });
                        }
                        $scope.import.result[i].subquestions = shuffle($scope.import.result[i].subquestions);
                        $scope.import.result[i].options = [];
                        for (var k = 0; k < $scope.import.result[i].subQuestions.length; k++)
                            $scope.import.result[i].options.push($scope.import.result[i].subQuestions[k].subQuestionId);
                    }
                    if ($scope.import.result[i].type === "LW" || $scope.import.result[i].type === "DT") {
                        var text = $scope.import.result[i].description;
                        $scope.import.result[i].frags = [];
                        var indexGroups = 0;
                        var index = 0;
                        for (var k = 0; k < text.length - 3; k++) {
                            switch (text[k]) {
                                case '[':
                                    if (text[k + 1] === '[' && text[k + 2] === ']' && text[k + 3] === ']') {
                                        if (index !== k)
                                            $scope.import.result[i].frags.push({ "type": "text", "data": $scope.import.result[i].description.substring(index, k) });
                                        k = k + 3;
                                        index = k + 1;
                                        $scope.import.result[i].frags.push({ "type": "group", "data": $scope.import.result[i].groupChoices[indexGroups] });
                                        indexGroups++;
                                    } break;
                                case ' ':
                                    $scope.import.result[i].frags.push({ "type": "text", "data": $scope.import.result[i].description.substring(index, k) });
                                    index = k + 1;
                                    break;
                            }
                        }
                        if (index !== $scope.import.result[i].description.length)
                            $scope.import.result[i].frags.push({ "type": "text", "data": $scope.import.result[i].description.substring(index, $scope.import.result[i].description.length) });
                        if ($scope.import.result[i].type === "DT") {
                            for (var k = 0; k < $scope.import.result[i].frags.length; k++)
                                if ($scope.import.result[i].frags[k].type === "group")
                                    $scope.import.result[i].frags[k].data.choice = { choiceId: "" };
                        }
                    }
                    if ($scope.import.result[i].type === "CA") {
                        $scope.import.result[i].descriptionC = $scope.import.result[i].description.toString();
                        for (var j = 0; j < $scope.import.result[i].variables.length; j++) {
                            $scope.import.result[i].variables[j].value = getRandomArbitrary(Number($scope.import.result[i].variables[j].min), Number($scope.import.result[i].variables[j].max)).toFixed($scope.import.result[i].count);
                            $scope.import.result[i].descriptionC = $scope.import.result[i].descriptionC.replace("{" + $scope.import.result[i].variables[j].name + "}", "(" + $scope.import.result[i].variables[j].name + "=" + $scope.import.result[i].variables[j].value + ")");
                        }
                        for (var j = 0; j < $scope.import.result[i].alternativesCalculated.length; j++) {
                            var exp = $scope.import.result[i].alternativesCalculated[j].formula;
                            for (var k = 0; k < $scope.import.result[i].variables.length; k++)
                                exp = exp.replace(new RegExp('{' + $scope.import.result[i].variables[k].name + '}', 'g'), $scope.import.result[i].variables[k].value);
                            exp = math.eval(exp);
                            var input = exp.toString();
                            var output = "";
                            for (var o = 0; o < input.split(" ").length; o++) {
                                var a = input.split(" ")[o];
                                try {
                                    a = Number(a);
                                    a = a.toFixed($scope.import.result[i].count);
                                }
                                catch (err) { }
                                try {
                                    if ($scope.import.result[i].format === "Decimales")
                                        a = Number(a).toFixed($scope.import.result[i].count);
                                    else
                                        a = math.format(Number(a), $scope.import.result[i].count);
                                }
                                catch (err) { }
                                if (a === "0.00")
                                    output = output;
                                else if (a !== "NaN")
                                    output = output + a;
                                else {
                                    output = output + input.split(" ")[o];
                                }
                            }

                            $scope.import.result[i].alternativesCalculated[j].value = output;
                            if ($scope.import.result[i].format === "Decimales") {
                                try {
                                    $scope.import.result[i].alternativesCalculated[j].value = exp.toFixed($scope.import.result[i].count);
                                }
                                catch (err) { }
                            }
                            else {
                                try {
                                    $scope.import.result[i].alternativesCalculated[j].value = math.format(exp, $scope.import.result[i].count);
                                }
                                catch (err) { }
                            }
                        }
                    }
                }
            }).catch(function (result) {
                $scope.import.result = [];
                $scope.import.selected = [];
            });
        };

        $scope.selectQuestion = function (question) {
            let index = $scope.import.selected.indexOf(question.id);
            if (index > -1) {
                $scope.import.selected.splice(index, 1);
            }
            else {
                $scope.import.selected.push(question.id);
            }
        };

        $scope.isSelected = function (question) {
            let index = $scope.import.selected.indexOf(question.id);
            return index > -1;
        };

        $scope.importQuestions = function () {
            var data = {
                "QuestionIds": $scope.import.selected,
                "ExamId": readParameters.get("e")
            };

            $http({
                method: 'POST',
                url: '/web/evaluations/importar-pregunta',
                data: _app.functions.toFormData(data),
                headers: { 'Content-Type': undefined }
            }).then(function (result) {
                $scope.ListQuestions = [];
                $http.get("/web/Evaluations/ListQuestions", {
                    params: { "e": $scope.ExamId }
                }).then(function (result) {
                    $scope.ListQuestions = result.data;
                }).catch(function (result) {
                    $scope.ListQuestions = [];
                });

            }).catch(function (result) {
                $scope.ListQuestions = [];
                $scope.import.selected = [];
            });
        };

        $scope.loadData();
    }

    //import exam
    {
        $scope.import2 = {
            filters: {
                termId: '',
                description: '',
                sectionId: ''
            },
            selected: null,
            result: []
        };

        $scope.updateSections = function () {
            $http.get("/web/evaluations/buscar-examenes/secciones/get", {
                params: {
                    "termId": $scope.import2.filters.termId
                }
            }).then(function (result) {
                $scope.import.data.sections = result.data;
            }).catch(function (result) {
                $scope.import.data.sections = [];
            });
        };

        $scope.searchExams2 = function () {
            $http.get("/web/evaluations/buscar-examenes/get", {
                params: {
                    "examId": $scope.ExamId,
                    "termId": $scope.import2.filters.termId,
                    "sectionId": $scope.import2.filters.sectionId,
                    "description": $scope.import2.filters.description
                }
            }).then(function (result) {
                $scope.import2.result = result.data;
            }).catch(function (result) {
                $scope.import2.result = [];
            });
        };

        $scope.selectExamToImport = function () {

            $http.post(`/web/evaluations/importar-examen/${$scope.import2.selected.id}/${readParameters.get("e")}`, {
            }).then(function (result) {
                $scope.import2.selected = null;

                $http.get("/web/Evaluations/ListQuestions", {
                    params: { "e": $scope.ExamId }
                }).then(function (result) {
                    $scope.ListQuestions = result.data;
                }).catch(function (result) {
                    $scope.ListQuestions = [];
                });

            }).catch(function (result) {
                $scope.import2.selected = null;
            });
        };
    }

    //rubrics
    {
        $scope.addRubric = function () {
            $scope.question.rubrics.push({
                id: "",
                score: 0,
                description: "",
                details: [{
                    id: '',
                    score: 0,
                    description: '',
                    deleted: false
                }, {
                    id: '',
                    score: 0,
                    description: '',
                    deleted: false
                }]
            });
            $scope.verifyRubrics();
        };

        $scope.addDetail = function (rubric) {
            rubric.details.push({
                id: '',
                score: 0,
                description: '',
                deleted: false
            });

            $scope.verifyRubrics();
        };

        $scope.deleteRubric = function (index) {
            if ($scope.question.rubrics[index].id == undefined || $scope.question.rubrics[index].id == '') {
                $scope.question.rubrics.splice(index, 1);
            }
            else {
                $scope.question.rubrics[index].deleted = true;
                for (var i = $scope.question.rubrics[index].details.length - 1; i >= 0; i--) {
                    if ($scope.question.rubrics[index].details[i].id == undefined || $scope.question.rubrics[index].details[i].id == '') {
                        $scope.question.rubrics[index].details[i].splice(i, 1);
                    }
                    else {
                        $scope.question.rubrics[index].details[i].deleted = true;
                    }
                }
            }

            $scope.verifyRubrics();
        };

        $scope.deleteDetail = function (rubric, index) {

            if (rubric.details[index].id == undefined || rubric.details[index].id == '') {
                rubric.details.splice(index, 1);
            }
            else {
                rubric.details[index].deleted = true;
            }

            $scope.verifyRubrics();
        };

        $scope.orderRubrics = function () {
            if ($scope.question.rubricType == 1) {
                for (var i = 0; i < $scope.question.rubrics.length; i++) {
                    $scope.question.rubrics[i].details.sort(function (a, b) {
                        if (a.score >= b.score) {
                            return 1;
                        }
                        else {
                            return -1;
                        }
                        return 0;
                    });
                }
            }
        };

        $scope.verifyRubrics = function () {
            if ($scope.question.type != "EN") return;
            $scope.validRubric = true;
            $scope.question.message = '';
            var total = 0;

            if ($scope.question.rubricType == 1) {
                for (var i = 0; i < $scope.question.rubrics.length; i++) {
                    if ($scope.question.rubrics[i].details.length == 0) {
                        $scope.question.rubrics[i].details.push({
                            id: '',
                            score: 0,
                            description: ''
                        });
                        $scope.question.rubrics[i].details.push({
                            id: '',
                            score: $scope.question.rubrics[i].score,
                            description: ''
                        });
                    }
                }

                for (var i = 0; i < $scope.question.rubrics.length; i++) {

                    if (!$scope.question.rubrics[i].deleted) {

                        if ($scope.question.rubrics[i].description == '' || $scope.question.rubrics[i].description == null) {
                            $scope.validRubric = false;
                            $scope.question.message = 'Hay campos no válidos.';
                        }

                        $scope.question.rubrics[i].message = '';
                        var zero = false;
                        var max = 0;

                        for (var j = 0; j < $scope.question.rubrics[i].details.length; j++) {

                            if (!$scope.question.rubrics[i].details[j].deleted) {

                                if ($scope.question.rubrics[i].details[j].description == '' || $scope.question.rubrics[i].details[j].description == null) {
                                    $scope.validRubric = false;
                                    $scope.question.rubrics[i].message = 'Hay campos no válidos.';
                                }

                                if (j != 0) {
                                    if ($scope.question.rubrics[i].details[0].score == $scope.question.rubrics[i].details[j].score) {
                                        $scope.question.rubrics[i].message = 'Los puntajes deben ser diferentes para cada nivel. ';
                                        $scope.validRubric = false;
                                    }
                                }

                                if ($scope.question.rubrics[i].details[j].score == 0) {
                                    zero = true;
                                }

                                if ($scope.question.rubrics[i].details[j].score > max) {
                                    max = $scope.question.rubrics[i].details[j].score;
                                }
                            }
                        }

                        if (!zero) {
                            $scope.question.rubrics[i].message += 'Al menos un nivel debe tener puntaje 0. ';
                            $scope.validRubric = false;
                        }

                        $scope.question.rubrics[i].score = max;
                        total += max;
                    }
                }

                if (total != parseFloat($scope.question.value)) {
                    $scope.question.message = `El puntaje máximo posible no es ${$scope.question.value}.`;
                    $scope.validRubric = false;
                }
            }
            else {
                for (var i = 0; i < $scope.question.rubrics.length; i++) {
                    if (!$scope.question.rubrics[i].deleted) {

                        if ($scope.question.rubrics[i].description == '' || $scope.question.rubrics[i].description == null) {
                            $scope.validRubric = false;
                            $scope.question.message = 'Hay campos no válidos.';
                        }

                        if ($scope.question.rubrics[i].score == 0) {
                            $scope.validRubric = false;
                            break;
                        } else {
                            total += $scope.question.rubrics[i].score;
                        }
                    }
                }

                if (total != parseFloat($scope.question.value)) {
                    $scope.question.message = `El puntaje máximo posible no es ${$scope.question.value}.`;
                    $scope.validRubric = false;
                }
            }
        };
    }

    $scope.examScore = function () {

        var sum = 0;

        for (var i = 0; i < $scope.ListQuestions.length; i++) {
            sum += $scope.ListQuestions[i].value;
        }

        return sum;
    };

    $scope.htmlToPlainText = function (html) {
        jQuery('<div>').html(html).text();
    };
});
app.directive('imageonload', function () {
    return {
        restrict: 'A',
        link: function (scope, element, attrs) {
            element.bind('load', function () {
                var test = this.height;
                //test = (test + 20) > 520 ? 520 : (test + 20);
                $(this).parent().css("height", test + "px");
            });
        }
    };
});
app.controller('ListExamAnswers', function (readParameters, $scope, $timeout, $http,$sce) {



    $scope.html = function (html) {
        return $sce.trustAsHtml(html);
    };

    $scope.AutoSize = function (width) {
        for (var i = 0; i < $scope.listquestions.length; i++)
            if ($scope.listquestions[i].type == "DI") {
                $scope.constant = width / $scope.listquestions[i].w;
                for (var j = 0; j < $scope.listquestions[i].subImagens; j++) {
                    var element = ev.target.parentNode.parentNode.children[2].children[i];
                    if (element.id != null) {
                        element.style.top = (element.parentNode.parentNode.children[0].getBoundingClientRect().height + 20) + "px";
                    }
                }
                $scope.$apply();
                continue;
            }
    }
    var estado = false;
    $scope.Resize = function () {
        if (estado) {
            return;
        }
        var element = document.getElementById("preview");
        if (typeof (element) == 'undefined' || element == null) {
            $timeout($scope.Resize, 250);
        }
        if (element != null) {
            var width = element.getBoundingClientRect().width;
            $scope.AutoSize(width);
            estado = true;
        }
    };
    function shuffle(a) {
        var j, x, i;
        for (i = a.length - 1; i > 0; i--) {
            j = Math.floor(Math.random() * (i + 1));
            x = a[i];
            a[i] = a[j];
            a[j] = x;
        }
        return a;
    }
    $scope.EvaluationId = readParameters.get("e");
    $http.get("/web/Evaluations/ListQuestions", {
        params: { "e": $scope.EvaluationId }
    }).then(function (result) {
        $scope.listquestions = result.data;
        for (var i = 0; i < $scope.listquestions.length; i++) {
            if ($scope.listquestions[i].imageRoute != null && $scope.listquestions[i].imageRoute != "") {
                var name = $scope.listquestions[i].imageRoute.toLowerCase();
                var lastDot = name.lastIndexOf('.');

                var fileName = name.substring(0, lastDot);
                var ext = name.substring(lastDot + 1);
                $scope.listquestions[i].isImage = (ext == "tif" || ext == "jpeg" || ext == "jpg" || ext == "gif" || ext == "png");
            }

            if ($scope.listquestions[i].type === "SC") {

                for (var k = 0; k < $scope.listquestions[i].alternatives.length; k++) {

                    if ($scope.listquestions[i].alternatives[k].image != null) {
                        $scope.listquestions[i].alternatives[k].imageUrl = `${window.location.origin}/archivos/${$scope.listquestions[i].alternatives[k].image}`;
                    }
                }
            }

            if ($scope.listquestions[i].type == "PA") {
                $scope.listquestions[i].subquestions = [];
                for (var k = 0; k < $scope.listquestions[i].subQuestions.length; k++) {
                    $scope.listquestions[i].subquestions.push({
                        "index": k,
                        "description": "",
                        "Answer": $scope.listquestions[i].subQuestions[k].answer,
                        "selected": "",
                        "id": $scope.listquestions[i].subQuestions[k].subQuestionId,
                        "isDistractor": $scope.listquestions[i].subQuestions[k].isDistractor
                    })
                }
                $scope.listquestions[i].options = [];
                for (var k = 0; k < $scope.listquestions[i].subQuestions.length; k++)
                    $scope.listquestions[i].options.push($scope.listquestions[i].subQuestions[k].subQuestionId);
            }
            if ($scope.listquestions[i].type == "LW" || $scope.listquestions[i].type == "DT") {
                var text = $scope.listquestions[i].description.replaceAll("&nbsp;", "");
                $scope.listquestions[i].frags = [];
                var indexGroups = 0;
                var index = 0;
                for (var k = 0; k < text.length - 3; k++) {
                    switch (text[k]) {
                        case '[':
                            if (text[k + 1] == '[' && text[k + 2] == ']' && text[k + 3] == ']') {
                                if (index != k)
                                    $scope.listquestions[i].frags.push({ "type": "text", "data": text.substring(index, k) });
                                k = k + 3;
                                index = k + 1;
                                $scope.listquestions[i].frags.push({ "type": "group", "data": $scope.listquestions[i].groupChoices[indexGroups] });
                                indexGroups++;
                            } break;
                        case ' ':
                            $scope.listquestions[i].frags.push({ "type": "text", "data": text.substring(index, k) });
                            index = k + 1;
                            break;
                    }
                }
                if (index != text.length)
                    $scope.listquestions[i].frags.push({ "type": "text", "data": text.substring(index, text.length) });
                if ($scope.listquestions[i].type == "DT") {
                    for (var k = 0; k < $scope.listquestions[i].frags.length; k++)
                        if ($scope.listquestions[i].frags[k].type == "group")
                            $scope.listquestions[i].frags[k].data.choice = { choiceId: "" };
                }
            }
            if ($scope.listquestions[i].type == "CA") {
                function getRandomArbitrary(min, max) {
                    return Math.random() * (max - min) + min;
                }
                $scope.listquestions[i].descriptionC = $scope.listquestions[i].description.toString();
                for (var j = 0; j < $scope.listquestions[i].variables.length; j++) {
                    $scope.listquestions[i].variables[j].value = getRandomArbitrary(Number($scope.listquestions[i].variables[j].min), Number($scope.listquestions[i].variables[j].max)).toFixed($scope.listquestions[i].count);
                    $scope.listquestions[i].descriptionC = $scope.listquestions[i].descriptionC.replace("{" + $scope.listquestions[i].variables[j].name + "}", "(" + $scope.listquestions[i].variables[j].name + "=" + $scope.listquestions[i].variables[j].value + ")");
                }
                for (var j = 0; j < $scope.listquestions[i].alternativesCalculated.length; j++) {
                    var exp = $scope.listquestions[i].alternativesCalculated[j].formula;
                    for (var k = 0; k < $scope.listquestions[i].variables.length; k++)
                        exp = exp.replace(new RegExp('{' + $scope.listquestions[i].variables[k].name + '}', 'g'), $scope.listquestions[i].variables[k].value);
                    exp = math.eval(exp);
                    if ($scope.listquestions[i].format == "Decimales") {
                        try {
                            $scope.listquestions[i].alternativesCalculated[j].value = math.format(exp, $scope.listquestions[i].count);
                        }
                        catch (err) { }
                        try {
                            $scope.listquestions[i].alternativesCalculated[j].value = exp.toFixed($scope.listquestions[i].count);
                        }
                        catch (err) { }
                    }
                    else {
                        try {
                            $scope.listquestions[i].alternativesCalculated[j].value = math.format(exp, $scope.listquestions[i].count);
                        }
                        catch (err) { }
                    }
                }
            }
            if ($scope.listquestions[i].type == "DI") {
                for (var j = 0; j < $scope.listquestions[i].subImagens.length; j++)
                    $scope.listquestions[i].groupChoices.push({ datagroupchoices: { "subimagenid": "" } });
            }
            if ($scope.listquestions[i].type == "IE") {
                for (var j = 0; j < $scope.listquestions[i].subInputs.length; j++)
                    $scope.listquestions[i].groupChoices.push({ datagroupchoices: { "subinputid": "" } });
            }
        }
        $http.get("/web/Evaluations/ListAnswersExam", {
            params: { "r": readParameters.get("r") }
        }).then(function (result) {
            for (var k = 0; k < $scope.listquestions.length; k++) {
                $scope.listquestions[k].detail = result.data.filter(obj => { return obj.questionId === $scope.listquestions[k].questionId })[0];
            }
            var cont = 0;
            for (var k = 0; k < $scope.listquestions.length; k++) {
                if ($scope.listquestions[k].type == "CA") {
                    for (var j = 0; j < $scope.listquestions[k].alternativesCalculated.length; j++) {
                        var exp = $scope.listquestions[k].alternativesCalculated[j].formula;
                        for (var i = 0; i < $scope.listquestions[k].variables.length; i++) {
                            if ($scope.listquestions[k].detail.elements[i] != undefined) {
                                $scope.listquestions[k].variables[i].value = $scope.listquestions[k].detail.elements[i].option;
                                exp = exp.replace(new RegExp('{' + $scope.listquestions[k].variables[i].name + '}', 'g'), $scope.listquestions[k].detail.elements[i].option);
                            }
                        }
                        exp = math.eval(exp);
                        if ($scope.listquestions[k].format == "Decimales") {
                            try {
                                $scope.listquestions[k].alternativesCalculated[j].value = math.format(exp, $scope.listquestions[k].count);
                            }
                            catch (err) { }
                            try {
                                $scope.listquestions[k].alternativesCalculated[j].value = exp.toFixed($scope.listquestions[k].count);
                            }
                            catch (err) { }
                        }
                        else {
                            try {
                                $scope.listquestions[k].alternativesCalculated[j].value = math.format(exp, $scope.listquestions[k].count);
                            }
                            catch (err) { }
                        }
                    }

                    $scope.listquestions[k].descriptionC = $scope.listquestions[k].description.toString();
                    for (var j = 0; j < $scope.listquestions[k].variables.length; j++) {
                        $scope.listquestions[k].descriptionC = $scope.listquestions[k].descriptionC.replace("{" + $scope.listquestions[k].variables[j].name + "}", "(" + $scope.listquestions[k].variables[j].name + "=" + $scope.listquestions[k].variables[j].value + ")");
                    }
                }
            }

            for (var k = 0; k < $scope.listquestions.length; k++) {
                if ($scope.listquestions[k].type == "LW") {
                    for (var j = 0; j < $scope.listquestions[k].frags.length; j++) {
                        if ($scope.listquestions[k].frags[j].type == "group") {
                            for (var o = 0; o < $scope.listquestions[k].frags[j].data.choices.length; o++) {
                                if ($scope.listquestions[k].detail != undefined && $scope.listquestions[k].detail != null && $scope.listquestions[k].detail.elements != null && $scope.listquestions[k].detail.elements != undefined && $scope.listquestions[k].detail.elements[cont] != undefined && $scope.listquestions[k].detail.elements[cont] != null) {

                                    var optionfound = $scope.listquestions[k].detail.elements.filter(obj => obj.option == $scope.listquestions[k].frags[j].data.choices[o].choiceId);
                                    if (optionfound.length > 0) {
                                        $scope.listquestions[k].frags[j].data.Choice = $scope.listquestions[k].frags[j].data.choices[o];
                                    }
                                }
                            }
                        }
                    }
                }
            }
            cont = 0;
            for (var k = 0; k < $scope.listquestions.length; k++) {
                if ($scope.listquestions[k].type == "DT") {
                    for (var j = 0; j < $scope.listquestions[k].frags.length; j++) {
                        if ($scope.listquestions[k].frags[j].type == "group") {
                            if ($scope.listquestions[k].frags[j].data.choices[0].choiceId == $scope.listquestions[k].detail.elements[cont].option)
                                $scope.listquestions[k].frags[j].data.choice = $scope.listquestions[k].frags[j].data.choices[0];
                            cont++;
                        }
                    }
                }
            }
            for (var k = 0; k < $scope.listquestions.length; k++) {
                if ($scope.listquestions[k].type == "PA") {
                    for (var o = 0; o < $scope.listquestions[k].subquestions.length; o++) {
                        if ($scope.listquestions[k].detail != undefined && $scope.listquestions[k].detail != null && $scope.listquestions[k].detail.elements != null && $scope.listquestions[k].detail.elements.length > 0) {
                            $scope.listquestions[k].subquestions[o].selected = $scope.listquestions[k].detail.elements[o].option;
                        }
                    }
                }
                if ($scope.listquestions[k].type == "MC") {
                    for (var o = 0; o < $scope.listquestions[k].alternatives.length; o++) {
                        if ($scope.listquestions[k].detail != undefined && $scope.listquestions[k].detail != null) {
                            var counter = $scope.listquestions[k].detail.elements.filter(f => f.option == $scope.listquestions[k].alternatives[o].alternativeId);
                            if (counter.length > 0) {
                                $scope.listquestions[k].alternatives[o].isChecked = true;
                            }
                        }
                    }
                }
                if ($scope.listquestions[k].type === "DI") {
                    for (var o = 0; o < $scope.listquestions[k].detail.elements.length; o++) {
                        if ($scope.listquestions[k].detail != undefined && $scope.listquestions[k].detail != null) {
                            if ($scope.listquestions[k].detail.elements[o].option != "" && $scope.listquestions[k].detail.elements[o].option != "-") {
                                $scope.listquestions[k].detail.elements[o].src = $scope.listquestions[k].subImagens.filter(obj => { return obj.subImageId === $scope.listquestions[k].detail.elements[o].option })[0].imageRoute;
                            }
                        }
                    }
                }

                if ($scope.listquestions[k].type === "SC") {

                    for (var l = 0; l < $scope.listquestions[k].alternatives.length; l++) {

                        if ($scope.listquestions[k].alternatives[l].image != null) {
                            $scope.listquestions[k].alternatives[l].imageUrl = `${window.location.origin}/archivos/${$scope.listquestions[k].alternatives[l].image}`;
                        }
                    }
                }
            }

            for (var i = $scope.listquestions.length - 1; i >= 0; i--) {
                if ($scope.listquestions[i].detail == undefined || $scope.listquestions[i] == null) {
                    $scope.listquestions.splice(i, 1);
                }
            }

            $scope.list = $scope.listquestions;

            setTimeout(function () {
                $scope.Resize();
            }, 50);
        })
            .catch(function (result) {
                $scope.listquestions = [];
            });
    }).catch(function (result) {
        $scope.list = [];
    });

    $http.get("/web/Evaluations/EvaluationDetail", {
        params: { "e": $scope.EvaluationId, "st": readParameters.get("st") }
    }).then(function (result) {
        $scope.Evaluation = result.data;
    }).catch(function (result) {
        $scope.Evaluation = [];
    });

    $http.get("/web/Evaluations/EvaluationFeedbacks", {
        params: { "e": $scope.EvaluationId, "r": readParameters.get("r") }
    }).then(function (result) {
        $scope.feedback = result.data;
    }).catch(function (result) {
        $scope.feedback = "";
    });

    $scope.DownloadFile = function (url) {
        if ($scope.hasPreview(url))
            $scope.previewFile(url);
        else
            window.open(url);
    };
    $scope.NumberToLetter = function (num) {
        return String.fromCharCode(97 + num) + ". ";
    };

    $scope.hasPreview = function (url) {
        if (url.toLowerCase().endsWith(".ppt") || url.toLowerCase().endsWith(".pptx"))
            return true;
        if (url.toLowerCase().endsWith(".doc") || url.toLowerCase().endsWith(".docx"))
            return true;
        if (url.toLowerCase().endsWith(".xls") || url.toLowerCase().endsWith(".xlsx"))
            return true;
        if (url.toLowerCase().includes(".pdf"))
            return true;
        return false;
    };

    $scope.previewFile = function (url) {
        document.getElementById("pdfViewer").style.display = "none";
        document.getElementById("officeViewer").style.display = "none";

        var extension = url.split('.').slice(-1)[0].toLowerCase();
        var source = `${window.location.origin}${url}`;

        if (extension == "pdf") {
            var viewer = document.getElementById("pdfViewer");
            viewer.style.display = "block";
            viewer.setAttribute("src", "");
            viewer.setAttribute("src", source);
        }
        else {
            var viewer = document.getElementById("officeViewer");
            viewer.style.display = "block";
            viewer.setAttribute("src", "https://view.officeapps.live.com/op/embed.aspx?src=" + `${window.location.origin}${url}`);
        }

        $("#qualification").modal("show");
    };
});
app.directive("ngFileSelect", function (fileReader, $timeout) {
    return {
        scope: {
            ngModel: '='
        },
        link: function ($scope, el) {
            function getFile(file) {
                if (file === null)
                    return;
                if (file.type != "image/bmp" && file.type != "image/png" && file.type != "image/jpeg") {
                    return;
                }
                fileReader.readAsDataUrl(file, $scope)
                    .then(function (result) {
                        $timeout(function () {
                            $scope.ngModel = result;
                        });
                    });
            }
            el.bind("change", function (e) {
                var file = (e.srcElement || e.target).files[0];
                getFile(file);
            });
        }
    };
});
app.factory("fileReader", function ($q, $log) {
    var onLoad = function (reader, deferred, scope) {
        return function () {
            scope.$apply(function () {
                deferred.resolve(reader.result);
            });
        };
    };
    var onError = function (reader, deferred, scope) {
        return function () {
            scope.$apply(function () {
                deferred.reject(reader.result);
            });
        };
    };
    var onProgress = function (reader, scope) {
        return function (event) {
            scope.$broadcast("fileProgress", {
                total: event.total,
                loaded: event.loaded
            });
        };
    };


    var getReader = function (deferred, scope) {
        var reader = new FileReader();
        reader.onload = onLoad(reader, deferred, scope);
        reader.onerror = onError(reader, deferred, scope);
        reader.onprogress = onProgress(reader, scope);
        return reader;
    };


    var readAsDataURL = function (file, scope) {
        if (file === null) {
            return;
        }
        if (file.type != "image/bmp" && file.type != "image/png" && file.type != "image/jpeg") {
            return;
        }
        var deferred = $q.defer();
        var reader = getReader(deferred, scope);
        reader.readAsDataURL(file);
        return deferred.promise;
    };
    return {
        readAsDataUrl: readAsDataURL
    };
});