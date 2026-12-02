function initFormControls(root) {

    const dom = initDom(root);

    initAgeCalculator(dom);
    // initDefaultBirthDate(dom);
    initDropdown(root, dom);
    initInputs(dom);

    initValidation(dom);
    initSubmit(root, dom);

    $.validator.unobtrusive.parse($(root).find("form"));
}



function initDom(root) {
    return {
        root,

        inputs: root.querySelectorAll('.custom-outline input:not([type="hidden"])'),

        // dropdown
        wrapper: root.querySelector('.custom-select-wrapper'),
        display: root.querySelector('.custom-display'),
        optionsList: root.querySelector('.custom-options'),
        hiddenInput: root.querySelector('#monthValue'),

        // date
        denInput: $(root).find("#Den"),
        mesicInput: $(root).find("#monthValue"),
        rokInput: $(root).find("#Rok"),
        mesicWrapper: $(root).find(".custom-select-wrapper"),
        dateError: $(root).find('[data-valmsg-for="DatumNarozeni"]'),

        // gender
        maleInput: $(root).find("#male"),
        femaleInput: $(root).find("#female"),
        genderError: $(root).find('[data-valmsg-for="Pohlavi"]'),

        // age
        vekInput: $(root).find("#Vek"),
        vekError: $(root).find('[data-valmsg-for="Vek"]'),

        // address
        addressInput: $(root).find("#addressInput"),
        addressError: $(root).find('[data-valmsg-for="Adresa.Adresa"]'),

        form: $(root).find("form")
    };
}

function initDefaultBirthDate(dom) {

    // pokud už něco je vyplněné, nic nepřepisuj
    if (!dom.denInput?.val() && !dom.mesicInput?.val() && !dom.rokInput?.val()) {

        // Den
        $("#Den").val("1").trigger("input");

        // Měsíc
        dom.hiddenInput.value = "6";

        const defaultMonth = dom.optionsList.querySelector('li[data-value="6"]');

        if (defaultMonth) {
            Array.from(dom.optionsList.querySelectorAll('li'))
                .forEach(o => o.classList.remove('selected'));

            defaultMonth.classList.add('selected');

            dom.display.textContent = defaultMonth.textContent;
            dom.display.classList.add('has-value');
        }

        // Rok
        $("#Rok").val("1994").trigger("input");

        // přepočet věku
        dom.calculateAge();
    }
}


function initDropdown(root, dom) {

    const optionItems = Array.from(dom.optionsList.querySelectorAll('li'));

    // --- předvyplnění (pokud už je hodnota) ---
    if (dom.hiddenInput.value) {
        const li = dom.optionsList.querySelector(`li[data-value="${dom.hiddenInput.value}"]`);
        if (li) {
            optionItems.forEach(o => o.classList.remove('selected'));

            li.classList.add('selected');
            dom.display.textContent = li.textContent;
            dom.display.classList.add('has-value');
        }
    }

    // --- otevření / zavření ---
    dom.display.addEventListener('click', () => {
        const isOpen = dom.optionsList.classList.toggle('show');

        blinkArrow(dom.display, isOpen);

        dom.display.classList.toggle('focused', isOpen);
    });

    // --- výběr položky ---
    optionItems.forEach(li => {
        li.addEventListener('click', () => {

            dom.display.textContent = li.textContent;
            dom.hiddenInput.value = li.dataset.value;

            dom.display.classList.add('has-value', 'focused');

            optionItems.forEach(o => o.classList.remove('selected'));
            li.classList.add('selected');

            dom.optionsList.classList.remove('show');

            blinkArrow(dom.display, false);

            if (dom.calculateAge) {
                dom.calculateAge();
            }

            initValidation(dom);
        });
    });

    // --- klik mimo dropdown ---
    dom.root.addEventListener('click', e => {
        if (!dom.wrapper.contains(e.target)) {
            dom.optionsList.classList.remove('show');
            dom.display.classList.remove('focused');

            if (!dom.hiddenInput.value) {
                dom.display.classList.remove('has-value');
            }
        }
    });
}



function blinkArrow(display, isOpen) {
    display.classList.add('blink');

    setTimeout(() => {
        display.classList.remove('blink');
        display.classList.toggle('active', isOpen);
    }, 30);
}


//function tryRemoveDateErrors(dom) {

//    debugger;

//    if (!dom.checkFullDate || dom.checkFullDate()) {


//        debugger;

//        dom.denInput.removeClass("input-validation-error");
//        dom.rokInput.removeClass("input-validation-error");
//        dom.mesicWrapper.removeClass("input-validation-error");

//        dom.vekInput.removeClass("input-validation-error");

//        dom.dateError.text("");
//        dom.vekError.text("");
//    }
//}



function initInputs(dom) {
    dom.inputs.forEach(input => {
        input.classList.toggle('has-value', !!input.value);

        input.addEventListener('input', () => {
            input.classList.toggle('has-value', !!input.value);
        });
    });
}


function initAgeCalculator(dom) {

    function calculateAge() {
        const day = parseInt(document.getElementById("Den")?.value);
        const month = parseInt(document.getElementById("monthValue")?.value);
        const year = parseInt(document.getElementById("Rok")?.value);

        if (!day || !month || !year) return;

        const today = new Date();
        const birthDate = new Date(year, month - 1, day);

        let age = today.getFullYear() - birthDate.getFullYear();

        const m = today.getMonth() - birthDate.getMonth();
        if (m < 0 || (m === 0 && today.getDate() < birthDate.getDate())) {
            age--;
        }

        document.getElementById("Vek").value = age;
    }

    //dom.denInput.on("input", calculateAge);
    //dom.rokInput.on("input", calculateAge);

    dom.calculateAge = calculateAge;
}




function initValidation(dom) {

    // Datum narození
    function checkFullDate() {
        const den = parseInt(dom.denInput.val().trim(), 10);
        const mesic = parseInt(dom.mesicInput.val().trim(), 10);
        const rok = parseInt(dom.rokInput.val().trim(), 10);
        const currentYear = new Date().getFullYear();

        if (isNaN(den) || isNaN(mesic) || isNaN(rok)) return false;
        if (den < 1 || den > 31 || mesic < 1 || mesic > 12 || rok < 1920 || rok > currentYear) return false;

        const d = new Date(rok, mesic - 1, den);
        return d.getFullYear() === rok && d.getMonth() + 1 === mesic && d.getDate() === den;
    }

    function tryRemoveDateErrors() {
        if (checkFullDate()) {
            dom.denInput.removeClass("input-validation-error");
            dom.rokInput.removeClass("input-validation-error");
            dom.mesicWrapper.removeClass("input-validation-error");

            dom.dateError.text("");
            dom.calculateAge()
        }
    }

    dom.denInput.on("input", tryRemoveDateErrors);
    dom.rokInput.on("input", tryRemoveDateErrors);

    dom.checkFullDate = checkFullDate;



    // Pohlaví
    function checkGender() {
        return dom.maleInput.is(":checked") || dom.femaleInput.is(":checked");
    }

    dom.maleInput.add(dom.femaleInput).on("change", function () {
        if (checkGender()) dom.genderError.text("");
    });

    dom.checkGender = checkGender;



    // Adresa 
    dom.addressInput.on("input", function () {
        if ($(this).val().trim()) {
            $(this).removeClass("input-validation-error");
            dom.addressError.text("");
        }
    });
}


function initSubmit(root, dom) {

    dom.form.on("submit", function (e) {

        let valid = true;


        //debugger;

        // reset chyb
        dom.dateError.text("");
        dom.genderError.text("");
        dom.addressError.text("");

        dom.addressInput.removeClass("input-validation-error");
        dom.denInput.removeClass("input-validation-error");
        dom.rokInput.removeClass("input-validation-error");
        dom.mesicWrapper.removeClass("input-validation-error");

        const den = dom.denInput.val().trim();
        const mesic = dom.mesicInput.val().trim();
        const rok = dom.rokInput.val().trim();

        // --- DATUM ---
        if (!den || !mesic || !rok) {
            dom.dateError.text("Zadejte celé datum narození (den, měsíc i rok).");

            dom.denInput.addClass("input-validation-error");
            dom.rokInput.addClass("input-validation-error");
            dom.mesicWrapper.addClass("input-validation-error");
            document.getElementById("Vek").value = "";

            valid = false;

        } else if (!dom.checkFullDate()) {
            dom.dateError.text("Zadejte platné datum narození.");

            dom.denInput.addClass("input-validation-error");
            dom.rokInput.addClass("input-validation-error");
            dom.mesicWrapper.addClass("input-validation-error");
            document.getElementById("Vek").value = "";

            valid = false;
        }

        // --- POHLAVÍ ---
        if (!dom.checkGender || !dom.checkGender()) {
            dom.genderError.text("Vyberte prosím pohlaví.");
            valid = false;
        }

        // --- ADRESA ---
        if (!dom.addressInput.val().trim()) {
            dom.addressError.text("Zadejte prosím adresu.");
            dom.addressInput.addClass("input-validation-error");
            valid = false;
        }

        // stop klasického submitu
        if (!valid) {
            e.preventDefault();
        }

        if (!dom.form.hasClass("ajax-modal-form")) {
            return;
        }

        if (valid) {
            e.preventDefault();

            $.ajax({
                type: "POST",
                url: dom.form.attr("action"),
                data: dom.form.serialize(),
                success: function (result) {

                    if (typeof result === "string") {
                        $("#editModalContent").html(result);

                        initFormControls(document.getElementById("editModalContent"));

                        $.validator.unobtrusive.parse("#editModalContent");
                    }
                    else if (result.success) {
                        $("#editModal").modal("hide");
                        peopleTable.ajax.reload(null, false);
                    }
                }
            });
        }
    });
}




//function initSubmit(root, dom) {

//    dom.form.on("submit", function (e) {

//        debugger;

//        let valid = true;

//        dom.dateError.text("");
//        dom.genderError.text("");
//        dom.addressError.text("");

//        const den = dom.denInput.val().trim();
//        const mesic = dom.mesicInput.val().trim();
//        const rok = dom.rokInput.val().trim();

//        if (!den || !mesic || !rok) {
//            dom.dateError.text("Zadejte celé datum narození.");
//            valid = false;
//        } else if (!dom.checkFullDate()) {
//            dom.dateError.text("Zadejte platné datum narození.");
//            valid = false;
//        }

//        if (!dom.checkGender()) {
//            dom.genderError.text("Vyberte pohlaví.");
//            valid = false;
//        }

//        if (!dom.addressInput.val().trim()) {
//            dom.addressError.text("Zadejte adresu.");
//            valid = false;
//        }

//        if (!valid) {
//            e.preventDefault();
//        }

//        if (!dom.form.hasClass("ajax-modal-form")) return;

//        if (valid) {
//            e.preventDefault();

//            $.ajax({
//                type: "POST",
//                url: dom.form.attr("action"),
//                data: dom.form.serialize(),
//                success: function (result) {

//                    if (typeof result === "string") {
//                        $("#editModalContent").html(result);
//                        initFormControls(document.getElementById("editModalContent"));
//                        $.validator.unobtrusive.parse("#editModalContent");
//                    }
//                    else if (result.success) {
//                        $("#editModal").modal("hide");
//                        peopleTable.ajax.reload(null, false);
//                    }
//                }
//            });
//        }
//    });
//}