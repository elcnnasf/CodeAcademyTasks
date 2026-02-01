function calculate(operator) {
      const n1 = parseFloat(document.getElementById("num1").value);
      const n2 = parseFloat(document.getElementById("num2").value);
      const resultInput = document.getElementById("result");

      if (isNaN(n1) || isNaN(n2)) {
        resultInput.value = "Zəhmət olmasa hər iki ədədi daxil edin";
        return;
      }

      let result;
      switch (operator) {
        case '+':
          result = n1 + n2;
          break;
        case '-':
          result = n1 - n2;
          break;
        case '*':
          result = n1 * n2;
          break;
        case '/':
          if (n2 === 0) {
            resultInput.value = "0-a bölmək olmaz";
            return;
          } 
          result = n1 / n2;
          break;
      }

      resultInput.value = result;
    }